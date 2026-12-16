
namespace FitnessCenterManagement.Notifications
{
    public class PushNotificationChannel : INotificationChannel
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine("=== PUSH NOTIFICATION ===");
            Console.WriteLine($"Device: {recipient}");
            Console.WriteLine($"Message: {message}");
        }
    }
}
