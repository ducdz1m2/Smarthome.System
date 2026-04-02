using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Smarthome.Application.Services.Catalog;
using Smarthome.Application.Services.Catalog.Variants;
using Smarthome.Application.Services.Chat;
using Smarthome.Application.Services.Content;
using Smarthome.Application.Services.Identity;
using Smarthome.Application.Services.Installation;
using Smarthome.Application.Services.Sales;
using Smarthome.Application.Services.Promotions;
using Smarthome.Application.Services.Inventory;
using Smarthome.Application.Services.Statistics;
using Smarthome.API.Hubs;
using Smarthome.API.Services;
using Smarthome.Application.Services.Notification;
using Smarthome.Domain.Entities.Identity;
using Smarthome.Domain.Interfaces;
using Smarthome.Infrastucture.Data;
using Smarthome.Infrastucture.Repositories;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Smarthome.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
            builder.Services.AddOpenApi();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddSignalR();

            // CORS - cho phép Angular frontend gọi API
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                    policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200", "https://localhost:7126")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials());
            });
            // Đăng ký các repository, service
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IProductQueryService, ProductQueryService>();
            builder.Services.AddScoped<IProductCommandService, ProductCommandService>();
            builder.Services.AddScoped<IProductImageService, ProductImageService>();
            builder.Services.AddScoped<IVariantService, VariantService>();
            builder.Services.AddScoped<IBrandService, BrandService>();

            // Identity
            builder.Services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            // JWT Authentication
            var jwt = builder.Configuration.GetSection("JwtSettings");
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt["Issuer"],
                    ValidAudience = jwt["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["SecretKey"]!))
                };
                // Hỗ trợ SignalR: token qua query string
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<IWarrantyService, WarrantyService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IWishlistService, WishlistService>();
            builder.Services.AddScoped<IBannerService, BannerService>();
            builder.Services.AddScoped<ICouponService, CouponService>();
            builder.Services.AddScoped<IPromotionService, PromotionService>();
            builder.Services.AddScoped<IInventoryService, InventoryService>();
            builder.Services.AddScoped<ISupplierService, SupplierService>();
            builder.Services.AddScoped<IChatService, ChatService>();
            builder.Services.AddScoped<IFileUploadService, FileUploadService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IInstallationService, InstallationService>();
            builder.Services.AddScoped<IInstallationNotificationService, InstallationNotificationService>();
            builder.Services.AddHostedService<PromotionExpiryChecker>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<IStatisticsService, StatisticsService>();
            builder.Services.AddScoped<IExcelExportService, ExcelExportService>();
            builder.Services.AddScoped<IProductAttributeService, ProductAttributeService>();
            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            else
            {
                app.UseHttpsRedirection();
            }

            // Static files for Products
            var imageFolderPath = Path.Combine("C:", "Smarthome_Media", "Products");
            if (!Directory.Exists(imageFolderPath))
            {
                Directory.CreateDirectory(imageFolderPath);
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(imageFolderPath),
                RequestPath = "/products"
            });

            // Static files for Banners
            var bannerFolderPath = Path.Combine("C:", "Smarthome_Media", "Banners");
            if (!Directory.Exists(bannerFolderPath))
            {
                Directory.CreateDirectory(bannerFolderPath);
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(bannerFolderPath),
                RequestPath = "/media/banners"
            });

            // Static files for Brand Logos
            var logosFolderPath = Path.Combine("C:", "Smarthome_Media", "Logos");
            if (!Directory.Exists(logosFolderPath))
            {
                Directory.CreateDirectory(logosFolderPath);
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(logosFolderPath),
                RequestPath = "/media/logos"
            });

            // Static files for Chat uploads
            var chatUploadsPath = Path.Combine("C:", "Smarthome_Media", "Chat");
            if (!Directory.Exists(chatUploadsPath))
            {
                Directory.CreateDirectory(chatUploadsPath);
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(chatUploadsPath),
                RequestPath = "/uploads/chat"
            });

            // Static files for User Avatars
            var avatarsFolderPath = Path.Combine("C:", "Smarthome_Media", "Avatars");
            if (!Directory.Exists(avatarsFolderPath))
            {
                Directory.CreateDirectory(avatarsFolderPath);
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(avatarsFolderPath),
                RequestPath = "/avatars"
            });

            app.UseCors("AllowAngular");
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();
            app.MapHub<ChatHub>("/hubs/chat");
            app.MapHub<NotificationHub>("/hubs/notifications");
            app.MapHub<InstallationHub>("/hubs/installation");

            // Seed roles
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
                foreach (var role in new[] { "Admin", "Customer", "Technician" })
                {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new AppRole { Name = role });
                }

                // Seed categories - cập nhật danh mục mới
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var existingCategoryNames = await db.Set<Smarthome.Domain.Entities.Catalog.Category>()
                    .Select(c => c.Name)
                    .ToListAsync();

                var categoriesToSeed = new[]
                {
                    // Chiếu sáng thông minh
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Đèn thông minh", Description = "Bóng đèn, đèn LED, đèn cảm ứng điều khiển qua app" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Đèn LED dây & Trang trí", Description = "Đèn LED dây RGB, đèn trang trí, đèn ngủ thông minh" },
                    
                    // Điều khiển & Công tắc
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Ổ cắm & Công tắc thông minh", Description = "Ổ cắm WiFi, công tắc cảm ứng, công tắc giọng nói" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Bộ điều khiển từ xa", Description = "Điều khiển hồng ngoại, RF, cảm ứng thông minh" },
                    
                    // An ninh & Giám sát
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Camera an ninh", Description = "Camera IP, camera ngoài trời, camera trong nhà, doorbell camera" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Khóa cửa thông minh", Description = "Khóa vân tay, khóa mã số, khóa thẻ từ, khóa Bluetooth" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Chuông cửa thông minh", Description = "Chuông cửa có camera, chuông cửa có màn hình" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Hệ thống báo động", Description = "Báo động chống trộm, còi hú, đèn chớp cảnh báo" },
                    
                    // Cảm biến
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Cảm biến chuyển động", Description = "Cảm biến PIR, cảm biến hồng ngoại, cảm biến siêu âm" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Cảm biến môi trường", Description = "Cảm biến nhiệt độ, độ ẩm, chất lượng không khí" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Cảm biến cửa & Cửa sổ", Description = "Cảm biến từ, cảm biến mở cửa, cảm biến rung" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Cảm biến khói & Gas", Description = "Cảm biến khói, cảm biến gas, cảm biến CO, CO2" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Cảm biến nước & Độ ẩm đất", Description = "Cảm biến rò rỉ nước, cảm biến mực nước, cảm biến đất" },
                    
                    // Điều hòa & Không khí
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Điều hòa thông minh", Description = "Điều khiển điều hòa, cảm biến nhiệt độ, máy lọc không khí" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Máy lọc không khí", Description = "Máy lọc bụi, khử mùi, diệt khuẩn thông minh" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Quạt thông minh", Description = "Quạt trần, quạt đứng, quạt treo tường điều khiển qua app" },
                    
                    // Rèm & Màn cửa
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Rèm & Màn cửa thông minh", Description = "Rèm điện tự động, màn cửa điều khiển từ xa" },
                    
                    // Giải trí & Âm thanh
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Loa & Màn hình thông minh", Description = "Loa thông minh, màn hình điều khiển trung tâm, smart display" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "TV & Âm thanh thông minh", Description = "Smart TV, soundbar, hệ thống âm thanh đa vùng" },
                    
                    // Hub & Điều khiển trung tâm
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Hub & Bộ điều khiển trung tâm", Description = "Smart hub, gateway, bộ điều khiển tập trung toàn bộ thiết bị" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Màn hình điều khiển", Description = "Màn hình cảm ứng, bảng điều khiển tường, tablet chuyên dụng" },
                    
                    // Tự động hóa
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Robot hút bụi", Description = "Robot hút bụi lau nhà, robot lau cửa sổ thông minh" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Máy tưới cây thông minh", Description = "Hệ thống tưới tự động, cảm biến đất, hẹn giờ thông minh" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Máy cho thú cưng", Description = "Máy cho ăn tự động, máy uống nước thông minh, camera thú cưng" },
                    
                    // Nhà bếp thông minh
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Thiết bị nhà bếp thông minh", Description = "Nồi chiên không khí, lò nướng, tủ lạnh, máy giặt thông minh" },
                    
                    // Phòng tắm thông minh
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Phòng tắm thông minh", Description = "Vòi sen thông minh, bồn cầu thông minh, gương thông minh" },
                    
                    // Năng lượng & Tiết kiệm
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Giám sát năng lượng", Description = "Đồng hồ điện thông minh, cảm biến tiêu thụ, bộ lưu điện" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Pin & Bộ lưu điện", Description = "Pin dự phòng, UPS, bộ sạc thông minh, năng lượng mặt trời" },
                    
                    // Sức khỏe & Thể thao
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Thiết bị sức khỏe thông minh", Description = "Cân sức khỏe, máy đo huyết áp, máy theo dõi giấc ngủ" },
                    
                    // Phụ kiện & Lắp đặt
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Phụ kiện & Cáp kết nối", Description = "Cáp, adapter, giá đỡ, phụ kiện lắp đặt thiết bị smarthome" },
                    new Smarthome.Domain.Entities.Catalog.Category { Name = "Giá đỡ & Kệ thông minh", Description = "Giá đỡ TV, kệ loa, giá treo camera, phụ kiện trang trí" },
                };

                var categoriesToAdd = categoriesToSeed
                    .Where(c => !existingCategoryNames.Contains(c.Name))
                    .ToList();

                if (categoriesToAdd.Any())
                {
                    db.Set<Smarthome.Domain.Entities.Catalog.Category>().AddRange(categoriesToAdd);
                    await db.SaveChangesAsync();
                }

                // Seed ProductAttributes - thuộc tính sản phẩm đa dạng
                var existingAttributeNames = await db.Set<Smarthome.Domain.Entities.Catalog.ProductAttribute>()
                    .Select(a => a.Name)
                    .ToListAsync();

                var attributesToSeed = new[]
                {
                    // Cơ bản
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Màu sắc" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Kích thước" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Trọng lượng" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Chất liệu" },
                    
                    // Điện - Chiếu sáng
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Công suất" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Điện áp" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Dòng điện" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Tuổi thọ đèn" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Nhiệt độ màu" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Độ sáng (Lumen)" },
                    
                    // Kết nối
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Kết nối" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Chuẩn kết nối" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Khoảng cách kết nối" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Tần số" },
                    
                    // Camera
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Độ phân giải" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Góc quay" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Tầm nhìn xa" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Chống nước" },
                    
                    // Pin
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Dung lượng pin" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Thời gian sử dụng" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Thời gian sạc" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Loại pin" },
                    
                    // Cảm biến
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Độ nhạy" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Phạm vi phát hiện" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Độ chính xác" },
                    
                    // Âm thanh
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Công suất loa" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Dải tần âm thanh" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Trở kháng" },
                    
                    // Khóa cửa
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Số lượng vân tay" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Số lượng mã số" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Loại khóa" },
                    
                    // Robot hút bụi
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Lực hút" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Diện tích làm sạch" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Độ ồn" },
                    
                    // Màn hình/Hub
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Kích thước màn" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Độ phân giải màn" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Bộ nhớ" },
                    
                    // Nhiệt độ/Môi trường
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Nhiệt độ hoạt động" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Độ ẩm hoạt động" },
                    
                    // Phần mềm/Tính năng
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Ứng dụng hỗ trợ" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Tương thích" },
                    new Smarthome.Domain.Entities.Catalog.ProductAttribute { Name = "Giọng nói hỗ trợ" },
                };

                var attributesToAdd = attributesToSeed
                    .Where(a => !existingAttributeNames.Contains(a.Name))
                    .ToList();

                if (attributesToAdd.Any())
                {
                    db.Set<Smarthome.Domain.Entities.Catalog.ProductAttribute>().AddRange(attributesToAdd);
                    await db.SaveChangesAsync();
                }
            }

            app.Run();
        }
    }
}
