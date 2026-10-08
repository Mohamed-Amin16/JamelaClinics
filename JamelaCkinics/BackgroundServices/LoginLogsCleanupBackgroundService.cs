using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace API.BackgroundServices
{
    public class LoginLogsCleanupBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<LoginLogsCleanupBackgroundService> _logger;

        private readonly TimeSpan _retentionPeriod = TimeSpan.FromDays(3);

        private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24);

        public LoginLogsCleanupBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<LoginLogsCleanupBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Background Service لتنظيف سجلات تسجيل الدخول بدأت العمل.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanupOldLogsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "حدث خطأ أثناء تنفيذ عملية تنظيف سجلات تسجيل الدخول القديمة.");
                }

                // الانتظار للوقت المحدد قبل الدورة القادمة (مثلاً كل 24 ساعة)
                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("Background Service لتنظيف سجلات تسجيل الدخول توقفت.");
        }

        private async Task CleanupOldLogsAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptCurrentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptTimeZone);

            // 2. طرح 3 أيام من تاريخ اليوم الحالي
            DateTime thresholdDate = egyptCurrentTime.AddDays(-3);

            _logger.LogInformation("جاري البحث عن سجلات تسجيل الدخول الأقدم من {ThresholdDate} لحذفها...", thresholdDate);

            // 3. حذف السجلات التي مر عليها أكثر من 3 أيام
            var deletedCount = await dbContext.Set<UserLoginLog>()
                .Where(l => l.LoginTime < thresholdDate)
                .ExecuteDeleteAsync(stoppingToken);

            if (deletedCount > 0)
            {
                _logger.LogInformation("تم بنجاح حذف {Count} من سجلات تسجيل الدخول القديمة.", deletedCount);
            }
            else
            {
                _logger.LogInformation("لا توجد سجلات قديمة لتنظيفها حالياً.");
            }
        }
    }
}
