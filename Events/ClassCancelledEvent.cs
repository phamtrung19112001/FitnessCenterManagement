
namespace FitnessCenterManagement.Events
{
    public record ClassCancelledEvent(
        int ClassId,
        string ClassName,
        DateTime CancelledAt,
        string Reason
    );
}
