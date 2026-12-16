
using FitnessCenterManagement.Events;
using FitnessCenterManagement.Notifications;

namespace FitnessCenterManagement.Observers
{
    public class MemberNotifier : IClassObserver
    {
        private readonly List<INotificationChannel> _channels;

        public MemberNotifier(List<INotificationChannel> channels)
        {
            _channels = channels;
        }

        public void OnClassCancelled(ClassCancelledEvent eventData)
        {
            string message =
                $"Class {eventData.ClassName} has been cancelled. " +
                $"Reason: {eventData.Reason}";

            Console.WriteLine("=== NOTIFY MEMBERS ===");

            foreach (var channel in _channels)
            {
                channel.Send("member@example.com", message);
            }
        }
    }
}
