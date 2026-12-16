
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Services.Strategies
{
    public interface IMembershipFeeStrategy
    {
        MembershipPlanType PlanType { get; }

        decimal CalculateFee(int months);
    }
}
