
namespace FitnessCenterManagement.Notifications
{
    public class EmailNotificationChannel : INotificationChannel
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine("=== EMAIL NOTIFICATION ===");
            Console.WriteLine($"To: {recipient}");
            Console.WriteLine($"Message: {message}");
        }
    }
}
