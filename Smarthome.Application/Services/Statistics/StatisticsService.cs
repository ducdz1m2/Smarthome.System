using Microsoft.EntityFrameworkCore;
using Smarthome.Application.DTOs.Statistics;
using Smarthome.Domain.Enums;
using Smarthome.Infrastucture.Data;
using System.Text;

namespace Smarthome.Application.Services.Statistics
{
    public interface IStatisticsService
    {
        Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
        Task<SalesStatsDto> GetSalesStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<ProductStatsDto> GetProductStatisticsAsync();
        Task<UserStatsDto> GetUserStatisticsAsync();
        Task<InventoryStatsDto> GetInventoryStatisticsAsync();
        Task<InstallationStatsDto> GetInstallationStatisticsAsync();
        Task<WarrantyStatsDto> GetWarrantyStatisticsAsync();
        Task<byte[]> ExportDashboardReportAsync(string format = "csv");
        Task<byte[]> ExportSalesReportAsync(DateTime? fromDate = null, DateTime? toDate = null, string format = "csv");
        Task<byte[]> ExportProductsReportAsync(string format = "csv");
        Task<byte[]> ExportUsersReportAsync(string format = "csv");
        Task<byte[]> ExportInventoryReportAsync(string format = "csv");
        Task<byte[]> ExportInstallationReportAsync(string format = "csv");
        Task<byte[]> ExportWarrantyReportAsync(string format = "csv");
        
        // Detailed entity exports
        Task<byte[]> ExportAllProductsAsync(string format = "csv");
        Task<byte[]> ExportAllOrdersAsync(string format = "csv");
        Task<byte[]> ExportAllWarehousesAsync(string format = "csv");
        Task<byte[]> ExportAllTechniciansAsync(string format = "csv");
        Task<byte[]> ExportAllSuppliersAsync(string format = "csv");
    }

    public class StatisticsService : IStatisticsService
    {
        private readonly AppDbContext _context;
        private readonly IExcelExportService _excelExportService;
        
        // Constants for InstallationBooking status
        private const string BookingStatusPending = "Pending";
        private const string BookingStatusScheduled = "Scheduled";
        private const string BookingStatusInProgress = "InProgress";
        private const string BookingStatusCompleted = "Completed";
        private const string BookingStatusCancelled = "Cancelled";

        public StatisticsService(AppDbContext context, IExcelExportService excelExportService)
        {
            _context = context;
            _excelExportService = excelExportService;
        }

        public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
        {
            var today = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

            var dto = new DashboardStatisticsDto
            {
                Overview = await GetOverviewStatsAsync(today, firstDayOfMonth),
                Sales = await GetSalesStatisticsAsync(),
                Products = await GetProductStatisticsAsync(),
                Users = await GetUserStatisticsAsync(),
                Inventory = await GetInventoryStatisticsAsync(),
                Installation = await GetInstallationStatisticsAsync(),
                Warranty = await GetWarrantyStatisticsAsync(),
                Promotions = await GetPromotionStatisticsAsync(),
                Charts = await GetChartDataAsync()
            };

            return dto;
        }

        private async Task<OverviewStatsDto> GetOverviewStatsAsync(DateTime today, DateTime firstDayOfMonth)
        {
            var totalOrders = await _context.Orders.CountAsync();
            var totalRevenue = await _context.Orders
                .Where(o => o.Status == OrderStatus.Delivered)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            var todayOrders = await _context.Orders
                .Where(o => o.CreatedDate.Date == today)
                .CountAsync();
            var todayRevenue = await _context.Orders
                .Where(o => o.CreatedDate.Date == today && o.Status == OrderStatus.Delivered)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            var lowStockThreshold = 10;
            var lowStockProducts = await _context.Products
                .Where(p => p.StockQuantity > 0 && p.StockQuantity < lowStockThreshold && p.IsActive)
                .CountAsync();

            return new OverviewStatsDto
            {
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                TotalProducts = await _context.Products.CountAsync(),
                TotalUsers = await _context.Users.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                TotalBrands = await _context.Brands.CountAsync(),
                TodayOrders = todayOrders,
                TodayRevenue = todayRevenue,
                PendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
                LowStockProducts = lowStockProducts
            };
        }

        public async Task<SalesStatsDto> GetSalesStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Orders.AsQueryable();
            
            if (fromDate.HasValue)
                query = query.Where(o => o.CreatedDate >= fromDate.Value);
            if (toDate.HasValue)
                query = query.Where(o => o.CreatedDate <= toDate.Value);

            var orders = await query.ToListAsync();
            var deliveredOrders = orders.Where(o => o.Status == OrderStatus.Delivered).ToList();

            var ordersByStatus = orders
                .GroupBy(o => o.Status.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            var last6Months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i))
                .Select(d => new { Year = d.Year, Month = d.Month, Key = $"{d.Month:00}/{d.Year}" })
                .Reverse()
                .ToList();

            var revenueByMonth = new Dictionary<string, decimal>();
            var ordersByMonth = new Dictionary<string, int>();

            foreach (var month in last6Months)
            {
                var monthOrders = await _context.Orders
                    .Where(o => o.CreatedDate.Year == month.Year && o.CreatedDate.Month == month.Month)
                    .ToListAsync();
                
                ordersByMonth[month.Key] = monthOrders.Count;
                revenueByMonth[month.Key] = monthOrders
                    .Where(o => o.Status == OrderStatus.Delivered)
                    .Sum(o => o.TotalAmount);
            }

            var ordersRaw = await _context.Orders
                .Select(o => new { o.PaymentMethod, o.Status, o.TotalAmount })
                .ToListAsync();

            var paymentMethodsData = ordersRaw
                .GroupBy(o => o.PaymentMethod)
                .Select(g => new
                {
                    Method = g.Key,
                    Count = g.Count(),
                    TotalRevenue = g.Sum(o => o.TotalAmount)
                })
                .ToList();

            var paymentMethods = paymentMethodsData.Select(g => new PaymentMethodStatDto
            {
                Method = g.Method,
                Count = g.Count,
                Revenue = g.TotalRevenue,
                Percentage = 0
            }).ToList();

            var deliveredRevenueByMethod = ordersRaw
                .Where(o => o.Status == OrderStatus.Delivered)
                .GroupBy(o => o.PaymentMethod)
                .Select(g => new { Method = g.Key, Revenue = g.Sum(o => o.TotalAmount) })
                .ToList();

            foreach (var method in paymentMethods)
            {
                var deliveredRevenue = deliveredRevenueByMethod.FirstOrDefault(d => d.Method == method.Method)?.Revenue ?? 0;
                method.Revenue = deliveredRevenue;
            }

            var totalRevenue = paymentMethods.Sum(p => p.Revenue);
            foreach (var method in paymentMethods)
            {
                method.Percentage = totalRevenue > 0 ? (double)(method.Revenue / totalRevenue * 100) : 0;
            }

            // Get top products data - fetch raw data first then process in memory
            var orderItemsRaw = await _context.OrderItems
                .Select(oi => new { oi.ProductId, oi.Quantity, oi.UnitPrice })
                .ToListAsync();
            
            var productsRaw = await _context.Products
                .Select(p => new { p.Id, p.Name })
                .ToListAsync();

            var topProductsData = orderItemsRaw
                .GroupBy(oi => oi.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Name = productsRaw.FirstOrDefault(p => p.Id == g.Key)?.Name ?? "Unknown",
                    Quantity = g.Sum(oi => oi.Quantity),
                    Revenue = g.Sum(oi => oi.UnitPrice * oi.Quantity),
                    SoldCount = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(p => p.SoldCount)
                .Take(10)
                .ToList();

            // Fetch products with images separately
            var productIds = topProductsData.Select(p => p.ProductId).ToList();
            var productsWithImages = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .Include(p => p.Images)
                .ToDictionaryAsync(p => p.Id, p => p);

            var topProductDtos = topProductsData.Select(p => new TopProductDto
            {
                Id = p.ProductId,
                Name = p.Name,
                ImageUrl = productsWithImages.ContainsKey(p.ProductId) 
                    ? productsWithImages[p.ProductId].Images?.FirstOrDefault()?.ImageUrl 
                    : null,
                Quantity = p.Quantity,
                Revenue = p.Revenue,
                SoldCount = p.SoldCount
            }).ToList();

            return new SalesStatsDto
            {
                TotalOrders = orders.Count,
                TotalRevenue = deliveredOrders.Sum(o => o.TotalAmount),
                AverageOrderValue = deliveredOrders.Any() ? deliveredOrders.Average(o => o.TotalAmount) : 0,
                CompletedOrders = deliveredOrders.Count,
                CancelledOrders = orders.Count(o => o.Status == OrderStatus.Cancelled),
                ReturnedOrders = orders.Count(o => o.Status == OrderStatus.Returned),
                PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending),
                ProcessingOrders = orders.Count(o => o.Status == OrderStatus.Processing),
                ShippingOrders = orders.Count(o => o.Status == OrderStatus.Shipping),
                DeliveredOrders = deliveredOrders.Count,
                OrdersByStatus = ordersByStatus,
                RevenueByMonth = revenueByMonth,
                OrdersByMonth = ordersByMonth,
                TopSellingProducts = topProductDtos,
                PaymentMethods = paymentMethods
            };
        }

        public async Task<ProductStatsDto> GetProductStatisticsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Comments)
                .ToListAsync();

            var productsByCategory = products
                .Where(p => p.Category != null)
                .GroupBy(p => p.Category!.Name)
                .ToDictionary(g => g.Key, g => g.Count());

            var productsByBrand = products
                .Where(p => p.Brand != null)
                .GroupBy(p => p.Brand!.Name)
                .ToDictionary(g => g.Key, g => g.Count());

            var lowStockThreshold = 10;

            var topRatedProducts = await _context.Products
                .Include(p => p.Comments)
                .Include(p => p.Images)
                .Where(p => p.Comments.Any())
                .ToListAsync();

            var topRated = topRatedProducts
                .OrderByDescending(p => p.Comments.Average(c => (double?)c.Rating) ?? 0)
                .Take(10)
                .ToList();

            var topRatedDtos = topRated.Select(p => new TopProductDto
            {
                Id = p.Id,
                Name = p.Name,
                ImageUrl = p.Images?.FirstOrDefault()?.ImageUrl,
                Rating = p.Comments.Average(c => (double?)c.Rating) ?? 0,
                ReviewCount = p.Comments.Count
            }).ToList();

            var totalReviews = await _context.ProductComments.CountAsync();
            var averageRating = await _context.ProductComments
                .AverageAsync(c => (double?)c.Rating) ?? 0;

            return new ProductStatsDto
            {
                TotalProducts = products.Count,
                ActiveProducts = products.Count(p => p.IsActive),
                InactiveProducts = products.Count(p => !p.IsActive),
                OutOfStockProducts = products.Count(p => p.StockQuantity == 0),
                LowStockProducts = products.Count(p => p.StockQuantity > 0 && p.StockQuantity < lowStockThreshold),
                TotalCategories = await _context.Categories.CountAsync(),
                TotalBrands = await _context.Brands.CountAsync(),
                ProductsByCategory = productsByCategory,
                ProductsByBrand = productsByBrand,
                TopRatedProducts = topRatedDtos,
                TotalReviews = totalReviews,
                AverageRating = Math.Round(averageRating, 1)
            };
        }

        public async Task<UserStatsDto> GetUserStatisticsAsync()
        {
            var today = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

            var newUsersThisMonth = await _context.Users
                .Where(u => u.CreatedDate >= firstDayOfMonth)
                .CountAsync();

            var newUsersToday = await _context.Users
                .Where(u => u.CreatedDate.Date == today)
                .CountAsync();

            var last6Months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i))
                .Select(d => new { Year = d.Year, Month = d.Month, Key = $"{d.Month:00}/{d.Year}" })
                .Reverse()
                .ToList();

            var usersByMonth = new Dictionary<string, int>();
            foreach (var month in last6Months)
            {
                var count = await _context.Users
                    .Where(u => u.CreatedDate.Year == month.Year && u.CreatedDate.Month == month.Month)
                    .CountAsync();
                usersByMonth[month.Key] = count;
            }

            // Get top customers using explicit join instead of Include
            // because Order has UserId but no navigation property to User
            var topCustomers = await (
                from user in _context.Users
                join order in _context.Orders on user.Id equals order.UserId into userOrders
                where userOrders.Any()
                select new TopCustomerDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    Avatar = user.Avatar,
                    OrderCount = userOrders.Count(),
                    TotalSpent = userOrders
                        .Where(o => o.Status == OrderStatus.Delivered)
                        .Sum(o => o.TotalAmount),
                    LastOrderDate = userOrders.Max(o => o.CreatedDate)
                }
            )
            .Where(c => c.TotalSpent > 0)  // Only include customers with delivered orders
            .OrderByDescending(c => c.TotalSpent)
            .Take(10)
            .ToListAsync();

            var oneMonthAgo = DateTime.Now.AddMonths(-1);
            
            // Fix ActiveUsers query to use explicit join
            var activeUsers = await (
                from user in _context.Users
                join order in _context.Orders on user.Id equals order.UserId into userOrders
                where userOrders.Any(o => o.CreatedDate >= oneMonthAgo)
                select user
            ).CountAsync();
            
            return new UserStatsDto
            {
                TotalUsers = await _context.Users.CountAsync(),
                NewUsersThisMonth = newUsersThisMonth,
                NewUsersToday = newUsersToday,
                ActiveUsers = activeUsers,
                UsersByMonth = usersByMonth,
                TopCustomers = topCustomers
            };
        }

        public async Task<InventoryStatsDto> GetInventoryStatisticsAsync()
        {
            var warehouses = await _context.Warehouses.ToListAsync();
            var firstWarehouseName = warehouses.FirstOrDefault()?.Name ?? "N/A";

            // Calculate stock by warehouse - tính tổng số lượng sản phẩm theo từng kho
            var stockByWarehouse = new Dictionary<string, int>();
            foreach (var warehouse in warehouses)
            {
                // Tạm thời lấy tổng số sản phẩm cho mỗi kho (sẽ cần điều chỉnh khi có InventoryLogs)
                stockByWarehouse[warehouse.Name] = await _context.Products
                    .Where(p => p.IsActive)
                    .SumAsync(p => (int?)p.StockQuantity) ?? 0;
            }
            if (!stockByWarehouse.Any())
            {
                stockByWarehouse["Chưa có kho"] = await _context.Products.SumAsync(p => (int?)p.StockQuantity) ?? 0;
            }

            var recentEntries = await _context.StockEntryDetails
                .Include(d => d.Product)
                .Include(d => d.StockEntry)
                .ThenInclude(se => se!.Supplier)
                .Where(d => d.StockEntry != null)
                .OrderByDescending(d => d.StockEntry!.EntryDate)
                .Take(10)
                .Select(d => new RecentStockEntryDto
                {
                    Id = d.Id,
                    ProductName = d.Product != null ? d.Product.Name : "N/A",
                    SupplierName = d.StockEntry != null && d.StockEntry.Supplier != null ? d.StockEntry.Supplier.Name : "N/A",
                    WarehouseName = firstWarehouseName,
                    Quantity = d.Quantity,
                    UnitCost = d.UnitCost,
                    EntryDate = d.StockEntry != null ? d.StockEntry.EntryDate : DateTime.MinValue
                })
                .ToListAsync();

            var totalValue = await _context.Products
                .SumAsync(p => (decimal?)p.StockQuantity * p.BasePrice) ?? 0;

            return new InventoryStatsDto
            {
                TotalWarehouses = await _context.Warehouses.CountAsync(),
                TotalSuppliers = await _context.Suppliers.CountAsync(),
                TotalStockEntries = await _context.StockEntries.CountAsync(),
                TotalInventoryValue = totalValue,
                LowStockCount = await _context.Products
                    .CountAsync(p => p.StockQuantity > 0 && p.StockQuantity < 10 && p.IsActive),
                OutOfStockCount = await _context.Products
                    .CountAsync(p => p.StockQuantity == 0 && p.IsActive),
                StockByWarehouse = stockByWarehouse,
                RecentStockEntries = recentEntries
            };
        }

        public async Task<InstallationStatsDto> GetInstallationStatisticsAsync()
        {
            var bookings = await _context.InstallationBookings.ToListAsync();
            var technicians = await _context.TechnicianProfiles.ToListAsync();

            var bookingsByStatus = bookings
                .GroupBy(b => b.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            var last6Months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i))
                .Select(d => new { Year = d.Year, Month = d.Month, Key = $"{d.Month:00}/{d.Year}" })
                .Reverse()
                .ToList();

            var bookingsByMonth = new Dictionary<string, int>();
            foreach (var month in last6Months)
            {
                var count = bookings
                    .Count(b => b.CreatedDate.Year == month.Year && b.CreatedDate.Month == month.Month);
                bookingsByMonth[month.Key] = count;
            }

            var topTechniciansQuery = await _context.TechnicianProfiles
                .Include(t => t.User)
                .Include(t => t.Bookings)
                .OrderByDescending(t => t.CompletedJobs)
                .Take(10)
                .ToListAsync();

            var topTechnicians = topTechniciansQuery.Select(t => new TopTechnicianDto
            {
                Id = t.Id,
                FullName = t.User.FullName,
                PhoneNumber = t.PhoneNumber,
                Rating = t.Rating,
                CompletedJobs = t.CompletedJobs,
                TotalRevenue = t.Bookings.Where(b => b.Status == BookingStatusCompleted).Sum(b => b.Fee)
            }).ToList();

            return new InstallationStatsDto
            {
                TotalTechnicians = technicians.Count,
                ActiveTechnicians = technicians.Count(t => t.IsAvailable),
                TotalBookings = bookings.Count,
                PendingBookings = bookings.Count(b => b.Status == BookingStatusPending),
                CompletedBookings = bookings.Count(b => b.Status == BookingStatusCompleted),
                CancelledBookings = bookings.Count(b => b.Status == BookingStatusCancelled),
                TotalInstallationRevenue = bookings.Where(b => b.Status == BookingStatusCompleted).Sum(b => b.Fee),
                AverageTechnicianRating = technicians.Any() ? (double)technicians.Average(t => t.Rating) : 0,
                TotalReviews = await _context.TechnicianReviews.CountAsync(),
                BookingsByStatus = bookingsByStatus,
                BookingsByMonth = bookingsByMonth,
                TopTechnicians = topTechnicians
            };
        }

        public async Task<WarrantyStatsDto> GetWarrantyStatisticsAsync()
        {
            var warranties = await _context.Warranties.ToListAsync();
            var claims = await _context.WarrantyClaims.ToListAsync();

            var claimsByStatus = claims
                .GroupBy(c => c.Status.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            var last6Months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i))
                .Select(d => new { Year = d.Year, Month = d.Month, Key = $"{d.Month:00}/{d.Year}" })
                .Reverse()
                .ToList();

            var warrantiesByMonth = new Dictionary<string, int>();
            foreach (var month in last6Months)
            {
                var count = warranties
                    .Count(w => w.CreatedDate.Year == month.Year && w.CreatedDate.Month == month.Month);
                warrantiesByMonth[month.Key] = count;
            }

            return new WarrantyStatsDto
            {
                TotalWarranties = warranties.Count,
                ActiveWarranties = warranties.Count(w => w.Status == Domain.Entities.Sales.WarrantyStatus.Active),
                ExpiredWarranties = warranties.Count(w => w.Status == Domain.Entities.Sales.WarrantyStatus.Expired),
                TotalClaims = claims.Count,
                PendingClaims = claims.Count(c => c.Status == Domain.Entities.Sales.ClaimStatus.Pending),
                ApprovedClaims = claims.Count(c => c.Status == Domain.Entities.Sales.ClaimStatus.Approved),
                RejectedClaims = claims.Count(c => c.Status == Domain.Entities.Sales.ClaimStatus.Rejected),
                CompletedClaims = claims.Count(c => c.Status == Domain.Entities.Sales.ClaimStatus.Completed),
                ClaimsByStatus = claimsByStatus,
                WarrantiesByMonth = warrantiesByMonth
            };
        }

        private async Task<PromotionStatsDto> GetPromotionStatisticsAsync()
        {
            var coupons = await _context.Coupons.ToListAsync();
            var banners = await _context.Banners.ToListAsync();
            var promotions = await _context.Promotions.ToListAsync();
            var now = DateTime.Now;

            return new PromotionStatsDto
            {
                TotalBanners = banners.Count,
                ActiveBanners = banners.Count(b => b.IsActive),
                TotalCoupons = coupons.Count,
                ActiveCoupons = coupons.Count(c => c.IsActive && (c.ExpiryDate == null || c.ExpiryDate >= now)),
                TotalPromotions = promotions.Count,
                ActivePromotions = promotions.Count(p => p.StartDate <= now && p.EndDate >= now),
                UsedCouponsCount = coupons.Sum(c => c.UsedCount),
                TotalDiscountAmount = coupons.Sum(c => c.DiscountValue * c.UsedCount)
            };
        }

        private async Task<ChartDataDto> GetChartDataAsync()
        {
            var last6Months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i))
                .Select(d => new { Year = d.Year, Month = d.Month, Label = $"{d.Month:00}/{d.Year}" })
                .Reverse()
                .ToList();

            var revenueChart = new List<ChartDataPointDto>();
            var ordersChart = new List<ChartDataPointDto>();
            var usersChart = new List<ChartDataPointDto>();

            foreach (var month in last6Months)
            {
                var monthOrders = await _context.Orders
                    .Where(o => o.CreatedDate.Year == month.Year && o.CreatedDate.Month == month.Month)
                    .ToListAsync();

                revenueChart.Add(new ChartDataPointDto
                {
                    Label = month.Label,
                    Value = monthOrders.Where(o => o.Status == OrderStatus.Delivered).Sum(o => o.TotalAmount),
                    Count = monthOrders.Count
                });

                ordersChart.Add(new ChartDataPointDto
                {
                    Label = month.Label,
                    Count = monthOrders.Count
                });

                var newUsers = await _context.Users
                    .Where(u => u.CreatedDate.Year == month.Year && u.CreatedDate.Month == month.Month)
                    .CountAsync();

                usersChart.Add(new ChartDataPointDto
                {
                    Label = month.Label,
                    Count = newUsers
                });
            }

            var ordersForChart = await _context.Orders
                .Select(o => new { o.Status })
                .ToListAsync();

            var orderStatusData = ordersForChart
                .GroupBy(o => o.Status)
                .Select(g => new PieChartDataDto
                {
                    Label = g.Key.ToString(),
                    Value = g.Count(),
                    Color = GetOrderStatusColor(g.Key)
                })
                .ToList();

            var categoriesWithProducts = await _context.Categories
                .Include(c => c.Products)
                .ToListAsync();

            var categoryData = categoriesWithProducts
                .Select(c => new PieChartDataDto
                {
                    Label = c.Name,
                    Value = c.Products.Count,
                    Color = GetRandomColor(c.Id)
                })
                .Where(c => c.Value > 0)
                .ToList();

            var ordersForPayment = await _context.Orders
                .Select(o => new { o.PaymentMethod })
                .ToListAsync();

            var paymentData = ordersForPayment
                .GroupBy(o => o.PaymentMethod)
                .Select(g => new PieChartDataDto
                {
                    Label = g.Key,
                    Value = g.Count(),
                    Color = GetRandomColor(g.Key.GetHashCode())
                })
                .ToList();

            return new ChartDataDto
            {
                RevenueChart = revenueChart,
                OrdersChart = ordersChart,
                UsersChart = usersChart,
                OrderStatusChart = orderStatusData,
                CategoryDistribution = categoryData,
                PaymentMethodChart = paymentData
            };
        }

        private string GetOrderStatusColor(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "#f59e0b",
                OrderStatus.Confirmed => "#3b82f6",
                OrderStatus.Processing => "#8b5cf6",
                OrderStatus.Shipping => "#06b6d4",
                OrderStatus.Delivered => "#10b981",
                OrderStatus.Cancelled => "#ef4444",
                OrderStatus.Returned => "#f97316",
                _ => "#6b7280"
            };
        }

        private string GetRandomColor(int seed)
        {
            var colors = new[] { "#3b82f6", "#10b981", "#f59e0b", "#ef4444", "#8b5cf6", "#06b6d4", "#f97316", "#84cc16", "#ec4899", "#6366f1" };
            return colors[Math.Abs(seed) % colors.Length];
        }

        #region Export Methods

        public async Task<byte[]> ExportDashboardReportAsync(string format = "csv")
        {
            var stats = await GetDashboardStatisticsAsync();
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                using var package = new OfficeOpenXml.ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("Tổng quan");
                
                // Title
                ws.Cells[1, 1].Value = "BÁO CÁO TỔNG QUAN HỆ THỐNG";
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.Font.Size = 14;
                ws.Cells[1, 1, 1, 2].Merge = true;
                
                ws.Cells[2, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                
                // Overview section
                int row = 4;
                ws.Cells[row, 1].Value = "1. TỔNG QUAN";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Chỉ số"; ws.Cells[row, 2].Value = "Giá trị";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                row++;
                ws.Cells[row, 1].Value = "Tổng đơn hàng"; ws.Cells[row++, 2].Value = stats.Overview.TotalOrders;
                ws.Cells[row, 1].Value = "Tổng doanh thu"; ws.Cells[row++, 2].Value = stats.Overview.TotalRevenue;
                ws.Cells[row, 1].Value = "Tổng sản phẩm"; ws.Cells[row++, 2].Value = stats.Overview.TotalProducts;
                ws.Cells[row, 1].Value = "Tổng người dùng"; ws.Cells[row++, 2].Value = stats.Overview.TotalUsers;
                ws.Cells[row, 1].Value = "Đơn hàng chờ xử lý"; ws.Cells[row++, 2].Value = stats.Overview.PendingOrders;
                ws.Cells[row, 1].Value = "Sản phẩm sắp hết hàng"; ws.Cells[row++, 2].Value = stats.Overview.LowStockProducts;
                
                // Sales section
                row++;
                ws.Cells[row, 1].Value = "2. BÁN HÀNG";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Chỉ số"; ws.Cells[row, 2].Value = "Giá trị";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                row++;
                ws.Cells[row, 1].Value = "Tổng đơn hàng"; ws.Cells[row++, 2].Value = stats.Sales.TotalOrders;
                ws.Cells[row, 1].Value = "Tổng doanh thu"; ws.Cells[row++, 2].Value = stats.Sales.TotalRevenue;
                ws.Cells[row, 1].Value = "Giá trị đơn TB"; ws.Cells[row++, 2].Value = stats.Sales.AverageOrderValue;
                ws.Cells[row, 1].Value = "Đã hoàn thành"; ws.Cells[row++, 2].Value = stats.Sales.CompletedOrders;
                ws.Cells[row, 1].Value = "Đã hủy"; ws.Cells[row++, 2].Value = stats.Sales.CancelledOrders;
                
                // Auto fit columns
                ws.Cells.AutoFitColumns();
                
                return package.GetAsByteArray();
            }
            
            // CSV format
            var csv = new StringBuilder();
            csv.AppendLine("BÁO CÁO TỔNG QUAN HỆ THỐNG");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("1. TỔNG QUAN");
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Tổng đơn hàng,{stats.Overview.TotalOrders}");
            csv.AppendLine($"Tổng doanh thu,{stats.Overview.TotalRevenue}");
            csv.AppendLine($"Tổng sản phẩm,{stats.Overview.TotalProducts}");
            csv.AppendLine($"Tổng người dùng,{stats.Overview.TotalUsers}");
            csv.AppendLine($"Đơn hàng chờ xử lý,{stats.Overview.PendingOrders}");
            csv.AppendLine($"Sản phẩm sắp hết hàng,{stats.Overview.LowStockProducts}");
            csv.AppendLine();
            csv.AppendLine("2. BÁN HÀNG");
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Tổng đơn hàng,{stats.Sales.TotalOrders}");
            csv.AppendLine($"Tổng doanh thu,{stats.Sales.TotalRevenue}");
            csv.AppendLine($"Giá trị đơn TB,{stats.Sales.AverageOrderValue:F0}");
            csv.AppendLine($"Đã hoàn thành,{stats.Sales.CompletedOrders}");
            csv.AppendLine($"Đã hủy,{stats.Sales.CancelledOrders}");
            csv.AppendLine();
            csv.AppendLine("3. SẢN PHẨM");
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Tổng sản phẩm,{stats.Products.TotalProducts}");
            csv.AppendLine($"Đang bán,{stats.Products.ActiveProducts}");
            csv.AppendLine($"Hết hàng,{stats.Products.OutOfStockProducts}");
            csv.AppendLine($"Đánh giá TB,{stats.Products.AverageRating}");
            csv.AppendLine();
            csv.AppendLine("4. NGƯỜI DÙNG");
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Tổng người dùng,{stats.Users.TotalUsers}");
            csv.AppendLine($"Mới tháng này,{stats.Users.NewUsersThisMonth}");
            csv.AppendLine($"Đang hoạt động,{stats.Users.ActiveUsers}");

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportSalesReportAsync(DateTime? fromDate = null, DateTime? toDate = null, string format = "csv")
        {
            var stats = await GetSalesStatisticsAsync(fromDate, toDate);
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                using var package = new OfficeOpenXml.ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("Bán hàng");
                
                // Title
                ws.Cells[1, 1].Value = "BÁO CÁO BÁN HÀNG";
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.Font.Size = 14;
                ws.Cells[1, 1, 1, 2].Merge = true;
                
                ws.Cells[2, 1].Value = $"Từ: {fromDate?.ToString("dd/MM/yyyy") ?? "Tất cả"} - Đến: {toDate?.ToString("dd/MM/yyyy") ?? "Tất cả"}";
                ws.Cells[3, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                
                // Summary
                int row = 5;
                ws.Cells[row, 1].Value = "Chỉ số"; ws.Cells[row, 2].Value = "Giá trị";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[row, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells[row, 2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                ws.Cells[row, 1].Value = "Tổng đơn hàng"; ws.Cells[row++, 2].Value = stats.TotalOrders;
                ws.Cells[row, 1].Value = "Tổng doanh thu"; ws.Cells[row++, 2].Value = stats.TotalRevenue;
                ws.Cells[row, 1].Value = "Giá trị đơn TB"; ws.Cells[row++, 2].Value = stats.AverageOrderValue;
                ws.Cells[row, 1].Value = "Đã hoàn thành"; ws.Cells[row++, 2].Value = stats.CompletedOrders;
                ws.Cells[row, 1].Value = "Đã hủy"; ws.Cells[row++, 2].Value = stats.CancelledOrders;
                ws.Cells[row, 1].Value = "Đang xử lý"; ws.Cells[row++, 2].Value = stats.ProcessingOrders;
                ws.Cells[row, 1].Value = "Đang giao"; ws.Cells[row++, 2].Value = stats.ShippingOrders;
                ws.Cells[row, 1].Value = "Chờ xử lý"; ws.Cells[row++, 2].Value = stats.PendingOrders;
                
                // Revenue by month
                row += 2;
                ws.Cells[row, 1].Value = "DOANH THU THEO THÁNG";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Tháng"; ws.Cells[row, 2].Value = "Doanh thu"; ws.Cells[row, 3].Value = "Số đơn";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = ws.Cells[row, 3].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells[row, 3].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                foreach (var month in stats.RevenueByMonth)
                {
                    var orders = stats.OrdersByMonth.ContainsKey(month.Key) ? stats.OrdersByMonth[month.Key] : 0;
                    ws.Cells[row, 1].Value = month.Key;
                    ws.Cells[row, 2].Value = month.Value;
                    ws.Cells[row, 3].Value = orders;
                    row++;
                }
                
                // Top products
                row += 2;
                ws.Cells[row, 1].Value = "SẢN PHẨM BÁN CHẠY";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Tên sản phẩm"; ws.Cells[row, 2].Value = "Số lượng"; ws.Cells[row, 3].Value = "Doanh thu";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = ws.Cells[row, 3].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells[row, 3].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                foreach (var product in stats.TopSellingProducts)
                {
                    ws.Cells[row, 1].Value = product.Name;
                    ws.Cells[row, 2].Value = product.SoldCount;
                    ws.Cells[row, 3].Value = product.Revenue;
                    row++;
                }
                
                ws.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
            
            // CSV format
            var csv = new StringBuilder();
            csv.AppendLine("BÁO CÁO BÁN HÀNG");
            csv.AppendLine($"Từ: {fromDate?.ToString("dd/MM/yyyy") ?? "Tất cả"} - Đến: {toDate?.ToString("dd/MM/yyyy") ?? "Tất cả"}");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Tổng đơn hàng,{stats.TotalOrders}");
            csv.AppendLine($"Tổng doanh thu,{stats.TotalRevenue}");
            csv.AppendLine($"Giá trị đơn TB,{stats.AverageOrderValue:F0}");
            csv.AppendLine($"Đã hoàn thành,{stats.CompletedOrders}");
            csv.AppendLine($"Đã hủy,{stats.CancelledOrders}");
            csv.AppendLine($"Đang xử lý,{stats.ProcessingOrders}");
            csv.AppendLine($"Đang giao,{stats.ShippingOrders}");
            csv.AppendLine($"Chờ xử lý,{stats.PendingOrders}");
            csv.AppendLine();
            csv.AppendLine("DOANH THU THEO THÁNG");
            csv.AppendLine("Tháng,Doanh thu,Số đơn");
            foreach (var month in stats.RevenueByMonth)
            {
                var orders = stats.OrdersByMonth.ContainsKey(month.Key) ? stats.OrdersByMonth[month.Key] : 0;
                csv.AppendLine($"{month.Key},{month.Value},{orders}");
            }
            csv.AppendLine();
            csv.AppendLine("SẢN PHẨM BÁN CHẠY");
            csv.AppendLine("Tên sản phẩm,Số lượng,Doanh thu");
            foreach (var product in stats.TopSellingProducts)
            {
                csv.AppendLine($"\"{product.Name}\",{product.SoldCount},{product.Revenue}");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportProductsReportAsync(string format = "csv")
        {
            var stats = await GetProductStatisticsAsync();
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                using var package = new OfficeOpenXml.ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("Sản phẩm");
                
                // Title
                ws.Cells[1, 1].Value = "BÁO CÁO SẢN PHẨM";
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.Font.Size = 14;
                ws.Cells[1, 1, 1, 2].Merge = true;
                ws.Cells[2, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                
                int row = 4;
                ws.Cells[row, 1].Value = "Chỉ số"; ws.Cells[row, 2].Value = "Giá trị";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[row, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                ws.Cells[row, 1].Value = "Tổng sản phẩm"; ws.Cells[row++, 2].Value = stats.TotalProducts;
                ws.Cells[row, 1].Value = "Đang bán"; ws.Cells[row++, 2].Value = stats.ActiveProducts;
                ws.Cells[row, 1].Value = "Ngừng bán"; ws.Cells[row++, 2].Value = stats.InactiveProducts;
                ws.Cells[row, 1].Value = "Hết hàng"; ws.Cells[row++, 2].Value = stats.OutOfStockProducts;
                ws.Cells[row, 1].Value = "Sắp hết hàng"; ws.Cells[row++, 2].Value = stats.LowStockProducts;
                ws.Cells[row, 1].Value = "Tổng đánh giá"; ws.Cells[row++, 2].Value = stats.TotalReviews;
                ws.Cells[row, 1].Value = "Đánh giá TB"; ws.Cells[row++, 2].Value = stats.AverageRating;
                
                // Products by category
                row += 2;
                ws.Cells[row, 1].Value = "SẢN PHẨM THEO DANH MỤC";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Danh mục"; ws.Cells[row, 2].Value = "Số lượng";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                foreach (var cat in stats.ProductsByCategory)
                {
                    ws.Cells[row, 1].Value = cat.Key;
                    ws.Cells[row++, 2].Value = cat.Value;
                }
                
                // Top rated products
                row += 2;
                ws.Cells[row, 1].Value = "SẢN PHẨM ĐÁNH GIÁ CAO";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Tên sản phẩm"; ws.Cells[row, 2].Value = "Đánh giá"; ws.Cells[row, 3].Value = "Số đánh giá";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = ws.Cells[row, 3].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 3].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                foreach (var product in stats.TopRatedProducts)
                {
                    ws.Cells[row, 1].Value = product.Name;
                    ws.Cells[row, 2].Value = product.Rating;
                    ws.Cells[row, 3].Value = product.ReviewCount;
                    row++;
                }
                
                ws.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
            
            // CSV format
            var csv = new StringBuilder();
            csv.AppendLine("BÁO CÁO SẢN PHẨM");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Tổng sản phẩm,{stats.TotalProducts}");
            csv.AppendLine($"Đang bán,{stats.ActiveProducts}");
            csv.AppendLine($"Ngừng bán,{stats.InactiveProducts}");
            csv.AppendLine($"Hết hàng,{stats.OutOfStockProducts}");
            csv.AppendLine($"Sắp hết hàng,{stats.LowStockProducts}");
            csv.AppendLine($"Tổng đánh giá,{stats.TotalReviews}");
            csv.AppendLine($"Đánh giá TB,{stats.AverageRating}");
            csv.AppendLine();
            csv.AppendLine("SẢN PHẨM THEO DANH MỤC");
            csv.AppendLine("Danh mục,Số lượng");
            foreach (var cat in stats.ProductsByCategory)
            {
                csv.AppendLine($"\"{cat.Key}\",{cat.Value}");
            }
            csv.AppendLine();
            csv.AppendLine("SẢN PHẨM THEO THƯƠNG HIỆU");
            csv.AppendLine("Thương hiệu,Số lượng");
            foreach (var brand in stats.ProductsByBrand)
            {
                csv.AppendLine($"\"{brand.Key}\",{brand.Value}");
            }
            csv.AppendLine();
            csv.AppendLine("SẢN PHẨM ĐÁNH GIÁ CAO");
            csv.AppendLine("Tên sản phẩm,Đánh giá,Số đánh giá");
            foreach (var product in stats.TopRatedProducts)
            {
                csv.AppendLine($"\"{product.Name}\",{product.Rating:F1},{product.ReviewCount}");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportUsersReportAsync(string format = "csv")
        {
            var stats = await GetUserStatisticsAsync();
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                using var package = new OfficeOpenXml.ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("Người dùng");
                
                ws.Cells[1, 1].Value = "BÁO CÁO NGƯỜI DÙNG";
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.Font.Size = 14;
                ws.Cells[1, 1, 1, 2].Merge = true;
                ws.Cells[2, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                
                int row = 4;
                ws.Cells[row, 1].Value = "Chỉ số"; ws.Cells[row, 2].Value = "Giá trị";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                ws.Cells[row, 1].Value = "Tổng người dùng"; ws.Cells[row++, 2].Value = stats.TotalUsers;
                ws.Cells[row, 1].Value = "Mới tháng này"; ws.Cells[row++, 2].Value = stats.NewUsersThisMonth;
                ws.Cells[row, 1].Value = "Mới hôm nay"; ws.Cells[row++, 2].Value = stats.NewUsersToday;
                ws.Cells[row, 1].Value = "Đang hoạt động"; ws.Cells[row++, 2].Value = stats.ActiveUsers;
                
                // Users by month
                row += 2;
                ws.Cells[row, 1].Value = "NGƯỜI DÙNG THEO THÁNG";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Tháng"; ws.Cells[row, 2].Value = "Số lượng";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                foreach (var month in stats.UsersByMonth)
                {
                    ws.Cells[row, 1].Value = month.Key;
                    ws.Cells[row++, 2].Value = month.Value;
                }
                
                // Top customers
                row += 2;
                ws.Cells[row, 1].Value = "KHÁCH HÀNG VIP";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Tên"; ws.Cells[row, 2].Value = "Email"; ws.Cells[row, 3].Value = "Số đơn"; 
                ws.Cells[row, 4].Value = "Tổng chi tiêu"; ws.Cells[row, 5].Value = "Ngày đặt cuối";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = ws.Cells[row, 3].Style.Font.Bold = true;
                ws.Cells[row, 4].Style.Font.Bold = ws.Cells[row, 5].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 5].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                foreach (var customer in stats.TopCustomers)
                {
                    ws.Cells[row, 1].Value = customer.FullName;
                    ws.Cells[row, 2].Value = customer.Email;
                    ws.Cells[row, 3].Value = customer.OrderCount;
                    ws.Cells[row, 4].Value = customer.TotalSpent;
                    ws.Cells[row, 5].Value = customer.LastOrderDate.ToString("dd/MM/yyyy");
                    row++;
                }
                
                ws.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
            
            // CSV format
            var csv = new StringBuilder();
            csv.AppendLine("BÁO CÁO NGƯỜI DÙNG");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Tổng người dùng,{stats.TotalUsers}");
            csv.AppendLine($"Mới tháng này,{stats.NewUsersThisMonth}");
            csv.AppendLine($"Mới hôm nay,{stats.NewUsersToday}");
            csv.AppendLine($"Đang hoạt động,{stats.ActiveUsers}");
            csv.AppendLine();
            csv.AppendLine("NGƯỜI DÙNG THEO THÁNG");
            csv.AppendLine("Tháng,Số lượng");
            foreach (var month in stats.UsersByMonth)
            {
                csv.AppendLine($"{month.Key},{month.Value}");
            }
            csv.AppendLine();
            csv.AppendLine("KHÁCH HÀNG VIP");
            csv.AppendLine("Tên,Email,Số đơn,Tổng chi tiêu,Ngày đặt cuối");
            foreach (var customer in stats.TopCustomers)
            {
                csv.AppendLine($"\"{customer.FullName}\",{customer.Email},{customer.OrderCount},{customer.TotalSpent},{customer.LastOrderDate:dd/MM/yyyy}");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportInventoryReportAsync(string format = "csv")
        {
            var stats = await GetInventoryStatisticsAsync();
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                using var package = new OfficeOpenXml.ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("Kho hàng");
                
                ws.Cells[1, 1].Value = "BÁO CÁO KHO HÀNG";
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.Font.Size = 14;
                ws.Cells[1, 1, 1, 2].Merge = true;
                ws.Cells[2, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                
                int row = 4;
                ws.Cells[row, 1].Value = "Chỉ số"; ws.Cells[row, 2].Value = "Giá trị";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[row, 1, row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                ws.Cells[row, 1].Value = "Tổng kho"; ws.Cells[row++, 2].Value = stats.TotalWarehouses;
                ws.Cells[row, 1].Value = "Tổng nhà cung cấp"; ws.Cells[row++, 2].Value = stats.TotalSuppliers;
                ws.Cells[row, 1].Value = "Số phiếu nhập"; ws.Cells[row++, 2].Value = stats.TotalStockEntries;
                ws.Cells[row, 1].Value = "Giá trị tồn kho"; ws.Cells[row++, 2].Value = stats.TotalInventoryValue;
                ws.Cells[row, 1].Value = "Sắp hết hàng"; ws.Cells[row++, 2].Value = stats.LowStockCount;
                ws.Cells[row, 1].Value = "Hết hàng"; ws.Cells[row++, 2].Value = stats.OutOfStockCount;
                
                // Stock by warehouse
                row += 2;
                ws.Cells[row, 1].Value = "TỒN KHO THEO KHO";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[row, 1, row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                foreach (var warehouse in stats.StockByWarehouse)
                {
                    ws.Cells[row, 1].Value = warehouse.Key ?? "N/A";
                    ws.Cells[row++, 2].Value = warehouse.Value;
                }
                
                // Recent stock entries
                row += 2;
                ws.Cells[row, 1].Value = "NHẬP KHO GẦN ĐÂY";
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                row++;
                ws.Cells[row, 1].Value = "Sản phẩm"; ws.Cells[row, 2].Value = "Nhà cung cấp"; ws.Cells[row, 3].Value = "Số lượng";
                ws.Cells[row, 4].Value = "Đơn giá"; ws.Cells[row, 5].Value = "Ngày nhập";
                ws.Cells[row, 1].Style.Font.Bold = ws.Cells[row, 2].Style.Font.Bold = ws.Cells[row, 3].Style.Font.Bold = true;
                ws.Cells[row, 4].Style.Font.Bold = ws.Cells[row, 5].Style.Font.Bold = true;
                ws.Cells[row, 1, row, 5].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[row, 1, row, 5].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                row++;
                foreach (var entry in stats.RecentStockEntries)
                {
                    ws.Cells[row, 1].Value = entry.ProductName ?? "N/A";
                    ws.Cells[row, 2].Value = entry.SupplierName ?? "N/A";
                    ws.Cells[row, 3].Value = entry.Quantity;
                    ws.Cells[row, 4].Value = entry.UnitCost;
                    ws.Cells[row, 5].Value = entry.EntryDate.ToString("dd/MM/yyyy");
                    row++;
                }
                
                ws.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
            
            // CSV format
            var csv = new StringBuilder();
            csv.AppendLine("BÁO CÁO KHO HÀNG");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Tổng kho,{stats.TotalWarehouses}");
            csv.AppendLine($"Tổng nhà cung cấp,{stats.TotalSuppliers}");
            csv.AppendLine($"Số phiếu nhập,{stats.TotalStockEntries}");
            csv.AppendLine($"Giá trị tồn kho,{stats.TotalInventoryValue}");
            csv.AppendLine($"Sắp hết hàng,{stats.LowStockCount}");
            csv.AppendLine($"Hết hàng,{stats.OutOfStockCount}");
            csv.AppendLine();
            csv.AppendLine("TỒN KHO THEO KHO");
            csv.AppendLine("Kho,Số lượng");
            foreach (var warehouse in stats.StockByWarehouse)
            {
                csv.AppendLine($"\"{warehouse.Key}\",{warehouse.Value}");
            }
            csv.AppendLine();
            csv.AppendLine("NHẬP KHO GẦN ĐÂY");
            csv.AppendLine("Sản phẩm,Nhà cung cấp,Số lượng,Đơn giá,Ngày nhập");
            foreach (var entry in stats.RecentStockEntries)
            {
                csv.AppendLine($"\"{entry.ProductName}\",\"{entry.SupplierName}\",{entry.Quantity},{entry.UnitCost},{entry.EntryDate:dd/MM/yyyy}");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportInstallationReportAsync(string format = "csv")
        {
            var stats = await GetInstallationStatisticsAsync();
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                return _excelExportService.CreateStyledReport("BÁO CÁO LẮP ĐẶT & KỸ THUẬT", (ws, startRow) =>
                {
                    int row = startRow;
                    
                    // Summary section
                    _excelExportService.StyleSectionTitle(ws.Cells[row, 1, row, 2]);
                    ws.Cells[row, 1].Value = "1. TỔNG QUAN LẮP ĐẶT";
                    row++;
                    
                    _excelExportService.StyleTableHeader(ws.Cells[row, 1, row, 2]);
                    ws.Cells[row, 1].Value = "Chỉ số"; ws.Cells[row, 2].Value = "Giá trị";
                    row++;
                    
                    _excelExportService.StyleDataCell(ws.Cells[row, 1]); _excelExportService.StyleDataCell(ws.Cells[row, 2], isNumber: true);
                    ws.Cells[row, 1].Value = "Tổng kỹ thuật viên"; ws.Cells[row++, 2].Value = stats.TotalTechnicians;
                    
                    _excelExportService.StyleDataCell(ws.Cells[row, 1]); _excelExportService.StyleDataCell(ws.Cells[row, 2], isNumber: true);
                    ws.Cells[row, 1].Value = "Đang rảnh"; ws.Cells[row++, 2].Value = stats.ActiveTechnicians;
                    
                    _excelExportService.StyleDataCell(ws.Cells[row, 1]); _excelExportService.StyleDataCell(ws.Cells[row, 2], isNumber: true);
                    ws.Cells[row, 1].Value = "Tổng lịch hẹn"; ws.Cells[row++, 2].Value = stats.TotalBookings;
                    
                    _excelExportService.StyleDataCell(ws.Cells[row, 1]); _excelExportService.StyleDataCell(ws.Cells[row, 2], isNumber: true);
                    ws.Cells[row, 1].Value = "Chờ xử lý"; ws.Cells[row++, 2].Value = stats.PendingBookings;
                    
                    _excelExportService.StyleDataCell(ws.Cells[row, 1]); _excelExportService.StyleDataCell(ws.Cells[row, 2], isNumber: true);
                    ws.Cells[row, 1].Value = "Hoàn thành"; ws.Cells[row++, 2].Value = stats.CompletedBookings;
                    
                    _excelExportService.StyleDataCell(ws.Cells[row, 1]); _excelExportService.StyleDataCell(ws.Cells[row, 2], isCurrency: true);
                    ws.Cells[row, 1].Value = "Doanh thu lắp đặt"; ws.Cells[row++, 2].Value = stats.TotalInstallationRevenue;
                    
                    // Top technicians
                    row += 2;
                    _excelExportService.StyleSectionTitle(ws.Cells[row, 1, row, 4]);
                    ws.Cells[row, 1].Value = "2. KỸ THUẬT VIÊN XUẤT SẮC";
                    row++;
                    
                    _excelExportService.StyleTableHeader(ws.Cells[row, 1, row, 4]);
                    ws.Cells[row, 1].Value = "Tên"; ws.Cells[row, 2].Value = "SĐT"; 
                    ws.Cells[row, 3].Value = "Đánh giá"; ws.Cells[row, 4].Value = "Công việc hoàn thành";
                    row++;
                    
                    int dataRow = row;
                    foreach (var tech in stats.TopTechnicians)
                    {
                        _excelExportService.StyleDataCell(ws.Cells[row, 1]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 2]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 3], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 4], isNumber: true);
                        _excelExportService.AddAlternateRowColor(ws.Cells[row, 1, row, 4], row - dataRow);
                        
                        ws.Cells[row, 1].Value = tech.FullName;
                        ws.Cells[row, 2].Value = tech.PhoneNumber;
                        ws.Cells[row, 3].Value = tech.Rating;
                        ws.Cells[row, 4].Value = tech.CompletedJobs;
                        row++;
                    }
                });
            }
            
            // CSV format
            var csv = new StringBuilder();
            csv.AppendLine("BÁO CÁO LẮP ĐẶT & KỸ THUẬT");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("Tổng kỹ thuật viên," + stats.TotalTechnicians);
            csv.AppendLine("Đang rảnh," + stats.ActiveTechnicians);
            csv.AppendLine("Tổng lịch hẹn," + stats.TotalBookings);
            csv.AppendLine("Chờ xử lý," + stats.PendingBookings);
            csv.AppendLine("Hoàn thành," + stats.CompletedBookings);
            csv.AppendLine("Doanh thu lắp đặt," + stats.TotalInstallationRevenue);
            csv.AppendLine();
            csv.AppendLine("KỸ THUẬT VIÊN XUẤT SẮC");
            csv.AppendLine("Tên,SĐT,Đánh giá,Công việc hoàn thành");
            foreach (var tech in stats.TopTechnicians)
            {
                csv.AppendLine($"\"{tech.FullName}\",\"{tech.PhoneNumber}\",{tech.Rating},{tech.CompletedJobs}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportWarrantyReportAsync(string format = "csv")
        {
            var stats = await GetWarrantyStatisticsAsync();
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                return _excelExportService.CreateStyledReport("BÁO CÁO BẢO HÀNH", (ws, startRow) =>
                {
                    int row = startRow;
                    
                    _excelExportService.StyleSectionTitle(ws.Cells[row, 1, row, 2]);
                    ws.Cells[row, 1].Value = "1. TỔNG QUAN BẢO HÀNH";
                    row++;
                    
                    _excelExportService.StyleTableHeader(ws.Cells[row, 1, row, 2]);
                    ws.Cells[row, 1].Value = "Chỉ số"; ws.Cells[row, 2].Value = "Giá trị";
                    row++;
                    
                    string[] labels = { "Tổng bảo hành", "Đang hoạt động", "Đã hết hạn", "Tổng yêu cầu", "Chờ xử lý", "Đã duyệt", "Từ chối", "Hoàn thành" };
                    int[] values = { stats.TotalWarranties, stats.ActiveWarranties, stats.ExpiredWarranties, 
                                    stats.TotalClaims, stats.PendingClaims, stats.ApprovedClaims, 
                                    stats.RejectedClaims, stats.CompletedClaims };
                    
                    for (int i = 0; i < labels.Length; i++)
                    {
                        _excelExportService.StyleDataCell(ws.Cells[row, 1]); 
                        _excelExportService.StyleDataCell(ws.Cells[row, 2], isNumber: true);
                        ws.Cells[row, 1].Value = labels[i];
                        ws.Cells[row++, 2].Value = values[i];
                    }
                });
            }
            
            var csv = new StringBuilder();
            csv.AppendLine("BÁO CÁO BẢO HÀNH");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("Tổng bảo hành," + stats.TotalWarranties);
            csv.AppendLine("Đang hoạt động," + stats.ActiveWarranties);
            csv.AppendLine("Đã hết hạn," + stats.ExpiredWarranties);
            csv.AppendLine("Tổng yêu cầu," + stats.TotalClaims);
            csv.AppendLine("Chờ xử lý," + stats.PendingClaims);
            csv.AppendLine("Đã duyệt," + stats.ApprovedClaims);
            csv.AppendLine("Từ chối," + stats.RejectedClaims);
            csv.AppendLine("Hoàn thành," + stats.CompletedClaims);
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAllProductsAsync(string format = "csv")
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
            
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                return _excelExportService.CreateStyledReport("DANH SÁCH SẢN PHẨM", (ws, startRow) =>
                {
                    int row = startRow;
                    
                    // Headers
                    _excelExportService.StyleTableHeader(ws.Cells[row, 1, row, 8]);
                    ws.Cells[row, 1].Value = "ID";
                    ws.Cells[row, 2].Value = "Tên sản phẩm";
                    ws.Cells[row, 3].Value = "Danh mục";
                    ws.Cells[row, 4].Value = "Thương hiệu";
                    ws.Cells[row, 5].Value = "Giá gốc";
                    ws.Cells[row, 6].Value = "Tồn kho";
                    ws.Cells[row, 7].Value = "Trạng thái";
                    ws.Cells[row, 8].Value = "Đánh giá TB";
                    row++;
                    
                    int dataRow = row;
                    foreach (var p in products)
                    {
                        var avgRating = p.Comments.Any() ? p.Comments.Average(c => c.Rating) : 0;
                        
                        _excelExportService.StyleDataCell(ws.Cells[row, 1], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 2]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 3]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 4]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 5], isCurrency: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 6], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 7]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 8], isNumber: true);
                        _excelExportService.AddAlternateRowColor(ws.Cells[row, 1, row, 8], row - dataRow);
                        
                        ws.Cells[row, 1].Value = p.Id;
                        ws.Cells[row, 2].Value = p.Name;
                        ws.Cells[row, 3].Value = p.Category?.Name ?? "N/A";
                        ws.Cells[row, 4].Value = p.Brand?.Name ?? "N/A";
                        ws.Cells[row, 5].Value = p.BasePrice;
                        ws.Cells[row, 6].Value = p.StockQuantity;
                        ws.Cells[row, 7].Value = p.IsActive ? "Đang bán" : "Ngừng bán";
                        ws.Cells[row, 8].Value = avgRating > 0 ? avgRating.ToString("F1") : "Chưa có";
                        row++;
                    }
                    
                    // Add total row
                    _excelExportService.AddTotalRow(ws.Cells[row, 1, row, 8]);
                    ws.Cells[row, 1].Value = "TỔNG";
                    ws.Cells[row, 6].Value = products.Sum(p => p.StockQuantity);
                });
            }
            
            var csv = new StringBuilder();
            csv.AppendLine("DANH SÁCH SẢN PHẨM");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("ID,Tên sản phẩm,Danh mục,Thương hiệu,Giá gốc,Tồn kho,Trạng thái,Đánh giá TB");
            
            foreach (var p in products)
            {
                var avgRating = p.Comments.Any() ? p.Comments.Average(c => c.Rating) : 0;
                csv.AppendLine($"{p.Id},\"{p.Name}\",\"{p.Category?.Name ?? "N/A"}\",\"{p.Brand?.Name ?? "N/A"}\",{p.BasePrice},{p.StockQuantity},{(p.IsActive ? "Đang bán" : "Ngừng bán")},{(avgRating > 0 ? avgRating.ToString("F1") : "Chưa có")}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAllOrdersAsync(string format = "csv")
        {
            // Lấy orders với UserId, sau đó join với Users để lấy thông tin
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.CreatedDate)
                .Take(1000)
                .ToListAsync();
            
            // Lấy danh sách UserId từ orders
            var userIds = orders.Select(o => o.UserId).Distinct().ToList();
            
            // Lấy thông tin users
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FullName, u.Email })
                .ToListAsync();
            
            var userDict = users.ToDictionary(u => u.Id, u => u);
            
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                return _excelExportService.CreateStyledReport("DANH SÁCH ĐƠN HÀNG", (ws, startRow) =>
                {
                    int row = startRow;
                    
                    _excelExportService.StyleTableHeader(ws.Cells[row, 1, row, 8]);
                    ws.Cells[row, 1].Value = "Mã ĐH";
                    ws.Cells[row, 2].Value = "Khách hàng";
                    ws.Cells[row, 3].Value = "Ngày đặt";
                    ws.Cells[row, 4].Value = "Tổng tiền";
                    ws.Cells[row, 5].Value = "Trạng thái";
                    ws.Cells[row, 6].Value = "Thanh toán";
                    ws.Cells[row, 7].Value = "Số SP";
                    ws.Cells[row, 8].Value = "Địa chỉ";
                    row++;
                    
                    int dataRow = row;
                    foreach (var o in orders)
                    {
                        _excelExportService.StyleDataCell(ws.Cells[row, 1], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 2]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 3]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 4], isCurrency: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 5]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 6]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 7], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 8]);
                        _excelExportService.AddAlternateRowColor(ws.Cells[row, 1, row, 8], row - dataRow);
                        
                        ws.Cells[row, 1].Value = $"DH{o.Id:D5}";
                        var user = userDict.ContainsKey(o.UserId) ? userDict[o.UserId] : null;
                        var customerName = user?.FullName ?? "Khách vãng lai";
                        ws.Cells[row, 2].Value = customerName;
                        ws.Cells[row, 3].Value = o.CreatedDate.ToString("dd/MM/yyyy HH:mm");
                        ws.Cells[row, 4].Value = o.TotalAmount;
                        ws.Cells[row, 5].Value = o.Status.ToString();
                        ws.Cells[row, 6].Value = o.PaymentMethod;
                        ws.Cells[row, 7].Value = o.OrderItems.Sum(oi => oi.Quantity);
                        ws.Cells[row, 8].Value = o.ShippingAddress?.Length > 50 ? o.ShippingAddress.Substring(0, 50) + "..." : o.ShippingAddress;
                        row++;
                    }
                    
                    _excelExportService.AddTotalRow(ws.Cells[row, 1, row, 8]);
                    ws.Cells[row, 1].Value = "TỔNG";
                    ws.Cells[row, 4].Value = orders.Sum(o => o.TotalAmount);
                });
            }
            
            var csv = new StringBuilder();
            csv.AppendLine("DANH SÁCH ĐƠN HÀNG");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("Mã ĐH,Khách hàng,Ngày đặt,Tổng tiền,Trạng thái,Thanh toán,Số SP");
            
            foreach (var o in orders)
            {
                var user = userDict.ContainsKey(o.UserId) ? userDict[o.UserId] : null;
                var customerName = user?.FullName ?? "Khách vãng lai";
                csv.AppendLine($"DH{o.Id:D5},\"{customerName}\",{o.CreatedDate:dd/MM/yyyy HH:mm},{o.TotalAmount},{o.Status},{o.PaymentMethod},{o.OrderItems.Sum(oi => oi.Quantity)}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAllWarehousesAsync(string format = "csv")
        {
            var warehouses = await _context.Warehouses
                .OrderBy(w => w.Name)
                .ToListAsync();
            
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                return _excelExportService.CreateStyledReport("DANH SÁCH KHO HÀNG", (ws, startRow) =>
                {
                    int row = startRow;
                    
                    _excelExportService.StyleTableHeader(ws.Cells[row, 1, row, 5]);
                    ws.Cells[row, 1].Value = "ID";
                    ws.Cells[row, 2].Value = "Tên kho";
                    ws.Cells[row, 3].Value = "Địa chỉ";
                    ws.Cells[row, 4].Value = "SĐT";
                    ws.Cells[row, 5].Value = "Trạng thái";
                    row++;
                    
                    int dataRow = row;
                    foreach (var w in warehouses)
                    {
                        _excelExportService.StyleDataCell(ws.Cells[row, 1], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 2]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 3]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 4]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 5]);
                        _excelExportService.AddAlternateRowColor(ws.Cells[row, 1, row, 5], row - dataRow);
                        
                        ws.Cells[row, 1].Value = w.Id;
                        ws.Cells[row, 2].Value = w.Name;
                        ws.Cells[row, 3].Value = w.Address;
                        ws.Cells[row, 4].Value = w.Code ?? "N/A";
                        ws.Cells[row, 5].Value = w.IsActive ? "Hoạt động" : "Ngừng";
                        row++;
                    }
                    
                    _excelExportService.AddTotalRow(ws.Cells[row, 1, row, 5]);
                    ws.Cells[row, 1].Value = "TỔNG";
                    ws.Cells[row, 2].Value = $"{warehouses.Count} kho";
                });
            }
            
            var csv = new StringBuilder();
            csv.AppendLine("DANH SÁCH KHO HÀNG");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("ID,Tên kho,Địa chỉ,SĐT,Trạng thái");
            
            foreach (var w in warehouses)
            {
                csv.AppendLine($"{w.Id},\"{w.Name}\",\"{w.Address}\",\"{w.Code ?? "N/A"}\",{(w.IsActive ? "Hoạt động" : "Ngừng")}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAllTechniciansAsync(string format = "csv")
        {
            var technicians = await _context.TechnicianProfiles
                .Include(t => t.User)
                .OrderByDescending(t => t.Rating)
                .ToListAsync();
            
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                return _excelExportService.CreateStyledReport("DANH SÁCH KỸ THUẬT VIÊN", (ws, startRow) =>
                {
                    int row = startRow;
                    
                    _excelExportService.StyleTableHeader(ws.Cells[row, 1, row, 7]);
                    ws.Cells[row, 1].Value = "ID";
                    ws.Cells[row, 2].Value = "Họ tên";
                    ws.Cells[row, 3].Value = "SĐT";
                    ws.Cells[row, 4].Value = "Email";
                    ws.Cells[row, 5].Value = "Đánh giá";
                    ws.Cells[row, 6].Value = "Công việc";
                    ws.Cells[row, 7].Value = "Trạng thái";
                    row++;
                    
                    int dataRow = row;
                    foreach (var t in technicians)
                    {
                        _excelExportService.StyleDataCell(ws.Cells[row, 1], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 2]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 3]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 4]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 5], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 6], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 7]);
                        _excelExportService.AddAlternateRowColor(ws.Cells[row, 1, row, 7], row - dataRow);
                        
                        ws.Cells[row, 1].Value = t.Id;
                        ws.Cells[row, 2].Value = t.User?.FullName ?? "N/A";
                        ws.Cells[row, 3].Value = t.PhoneNumber;
                        ws.Cells[row, 4].Value = t.User?.Email ?? "N/A";
                        ws.Cells[row, 5].Value = t.Rating;
                        ws.Cells[row, 6].Value = t.CompletedJobs;
                        ws.Cells[row, 7].Value = t.IsAvailable ? "Sẵn sàng" : "Bận";
                        row++;
                    }
                    
                    _excelExportService.AddTotalRow(ws.Cells[row, 1, row, 7]);
                    ws.Cells[row, 1].Value = "TỔNG";
                    ws.Cells[row, 2].Value = $"{technicians.Count} KTV";
                });
            }
            
            var csv = new StringBuilder();
            csv.AppendLine("DANH SÁCH KỸ THUẬT VIÊN");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("ID,Họ tên,SĐT,Email,Đánh giá,Công việc,Trạng thái");
            
            foreach (var t in technicians)
            {
                csv.AppendLine($"{t.Id},\"{t.User?.FullName ?? "N/A"}\",\"{t.PhoneNumber}\",\"{t.User?.Email ?? "N/A"}\",{t.Rating},{t.CompletedJobs},{(t.IsAvailable ? "Sẵn sàng" : "Bận")}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAllSuppliersAsync(string format = "csv")
        {
            var suppliers = await _context.Suppliers
                .OrderBy(s => s.Name)
                .ToListAsync();
            
            var isExcel = format.ToLower() == "excel" || format.ToLower() == "xlsx";
            
            if (isExcel)
            {
                return _excelExportService.CreateStyledReport("DANH SÁCH NHÀ CUNG CẤP", (ws, startRow) =>
                {
                    int row = startRow;
                    
                    _excelExportService.StyleTableHeader(ws.Cells[row, 1, row, 6]);
                    ws.Cells[row, 1].Value = "ID";
                    ws.Cells[row, 2].Value = "Tên NCC";
                    ws.Cells[row, 3].Value = "Người liên hệ";
                    ws.Cells[row, 4].Value = "SĐT";
                    ws.Cells[row, 5].Value = "Email";
                    ws.Cells[row, 6].Value = "Địa chỉ";
                    row++;
                    
                    int dataRow = row;
                    foreach (var s in suppliers)
                    {
                        _excelExportService.StyleDataCell(ws.Cells[row, 1], isNumber: true);
                        _excelExportService.StyleDataCell(ws.Cells[row, 2]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 3]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 4]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 5]);
                        _excelExportService.StyleDataCell(ws.Cells[row, 6]);
                        _excelExportService.AddAlternateRowColor(ws.Cells[row, 1, row, 6], row - dataRow);
                        
                        ws.Cells[row, 1].Value = s.Id;
                        ws.Cells[row, 2].Value = s.Name;
                        ws.Cells[row, 3].Value = s.ContactName;
                        ws.Cells[row, 4].Value = s.Phone ?? "N/A";
                        ws.Cells[row, 5].Value = s.Email;
                        ws.Cells[row, 6].Value = s.Address;
                        row++;
                    }
                    
                    _excelExportService.AddTotalRow(ws.Cells[row, 1, row, 6]);
                    ws.Cells[row, 1].Value = "TỔNG";
                    ws.Cells[row, 2].Value = $"{suppliers.Count} NCC";
                });
            }
            
            var csv = new StringBuilder();
            csv.AppendLine("DANH SÁCH NHÀ CUNG CẤP");
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();
            csv.AppendLine("ID,Tên NCC,Người liên hệ,SĐT,Email,Địa chỉ");
            
            foreach (var s in suppliers)
            {
                csv.AppendLine($"{s.Id},\"{s.Name}\",\"{s.ContactName}\",\"{s.Phone ?? ""}\",\"{s.Email}\",\"{s.Address}\"");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        #endregion
    }
}
