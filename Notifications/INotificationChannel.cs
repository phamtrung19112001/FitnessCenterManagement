
namespace FitnessCenterManagement.Notifications
{
    public interface INotificationChannel
    {
        void Send(string recipient, string message);
    }
}
