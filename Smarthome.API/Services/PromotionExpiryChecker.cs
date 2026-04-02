using Smarthome.Application.Services.Notification;
using Smarthome.Domain.Entities.Promotions;
using Smarthome.Domain.Interfaces;

namespace Smarthome.API.Services
{
    /// <summary>
    /// Background service chạy mỗi giờ, kiểm tra khuyến mãi vừa hết hạn và notify admin.
    /// </summary>
    public class PromotionExpiryChecker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PromotionExpiryChecker> _logger;

        public PromotionExpiryChecker(IServiceScopeFactory scopeFactory, ILogger<PromotionExpiryChecker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await CheckExpiredPromotions();
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task CheckExpiredPromotions()
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var notifService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                var now = DateTime.Now;
                // Lấy các promotion hết hạn trong vòng 1 giờ qua (để tránh notify lại)
                var recentlyExpired = await unitOfWork.Repository<Promotion>().FindAsync(p =>
                    p.EndDate >= now.AddHours(-1) && p.EndDate < now);

                foreach (var promo in recentlyExpired)
                {
                    await notifService.NotifyAdminPromotionExpiredAsync(promo.Name);
                    _logger.LogInformation("Notified admin: promotion '{Name}' expired.", promo.Name);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking expired promotions.");
            }
        }
    }
}
