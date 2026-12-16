
using System;

namespace FitnessCenterManagement.Services.Logging
{
    public class LoggerService : ILoggerService
    {
        public void Log(string message)
        {
            Console.WriteLine(
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}"
            );
        }
    }
}
