
namespace FitnessCenterManagement.Notifications
{
    public class SmsNotificationChannel : INotificationChannel
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine("=== SMS NOTIFICATION ===");
            Console.WriteLine($"Phone: {recipient}");
            Console.WriteLine($"Message: {message}");
        }
    }
}
