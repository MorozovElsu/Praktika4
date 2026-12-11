
namespace NotifyWebApp.Services
{
    public class NotificationLog
    {
        private readonly string _logPath;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public NotificationLog(IWebHostEnvironment environment)
        {
            var directory = Path.Combine(
                environment.ContentRootPath,
                "App_Data");

            _logPath = Path.Combine(
                directory,
                "notifications.log");
        }

        public async Task WriteAsync(
            string channel,
            string recipient,
            string result)
        {
            await _semaphore.WaitAsync();

            try
            {
                var directory = Path.GetDirectoryName(_logPath)!;

                Directory.CreateDirectory(directory);

                var line =
                    $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} | " +
                    $"Канал: {channel} | " +
                    $"Получатель: {recipient} | " +
                    $"Результат: {result}" +
                    Environment.NewLine;

                await File.AppendAllTextAsync(
                    _logPath,
                    line);
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
