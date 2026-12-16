
using FitnessCenterManagement.Events;

namespace FitnessCenterManagement.Observers
{
    public interface IClassObserver
    {
        void OnClassCancelled(ClassCancelledEvent eventData);
    }
}
