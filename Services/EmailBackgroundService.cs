
using OrdersBGService.Data;
using Microsoft.EntityFrameworkCore;


namespace OrdersBGService.Services
{
    public class EmailBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly ILogger<EmailBackgroundService> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromSeconds(20);
        private const int BatchSize = 25;

        public EmailBackgroundService(IServiceProvider sp, ILogger<EmailBackgroundService> logger)
        {
            _sp = sp;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Email background worker started.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                    var pending = await db.EmailQueue
                        .Where(e => !e.IsSent && e.Attempts < 5)
                        .OrderBy(e => e.CreatedAt)
                        .Take(BatchSize)
                        .ToListAsync(stoppingToken);

                    foreach (var mail in pending)
                    {
                        try
                        {
                            await sender.SendAsync(mail.ToEmail, mail.Subject, mail.Body, stoppingToken);
                            mail.IsSent = true;
                            mail.SentAt = DateTime.UtcNow;
                            mail.LastError = null;
                        }
                        catch (Exception ex)
                        {
                            mail.Attempts += 1;
                            mail.LastError = ex.Message[..Math.Min(ex.Message.Length, 1900)];
                            _logger.LogError(ex, "Failed sending email queue item {Id}", mail.Id);
                        }
                    }

                    if (pending.Count > 0)
                    {
                        await db.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Email worker loop error.");
                }

                try
                {
                    await Task.Delay(_interval, stoppingToken);
                }
                catch (TaskCanceledException) { }
            }
            _logger.LogInformation("Email background worker stopped.");
        }
    }
}
