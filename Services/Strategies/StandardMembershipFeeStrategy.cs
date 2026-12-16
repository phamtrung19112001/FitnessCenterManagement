
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Services.Strategies
{
    public class StandardMembershipFeeStrategy : IMembershipFeeStrategy
    {
        public MembershipPlanType PlanType =>
            MembershipPlanType.Standard;

        public decimal CalculateFee(int months)
        {
            return MembershipFeeHelper.CalculateFee(
                800000m,
                months);
        }
    }
}
