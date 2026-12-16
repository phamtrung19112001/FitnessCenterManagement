
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Services.Strategies
{
    public class BasicMembershipFeeStrategy : IMembershipFeeStrategy
    {
        public MembershipPlanType PlanType =>
            MembershipPlanType.Basic;

        public decimal CalculateFee(int months)
        {
            return MembershipFeeHelper.CalculateFee(
                500000m,
                months);
        }
    }
}
