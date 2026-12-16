
using FitnessCenterManagement.Events;

namespace FitnessCenterManagement.Observers
{
    public class ClassEventPublisher
    {
        private readonly List<IClassObserver> _observers = new();

        public void Subscribe(IClassObserver observer)
        {
            _observers.Add(observer);
        }

        public void Unsubscribe(IClassObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify(ClassCancelledEvent eventData)
        {
            foreach (var observer in _observers)
            {
                observer.OnClassCancelled(eventData);
            }
        }
    }
}
