
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Services.Strategies
{
    public class VipMembershipFeeStrategy : IMembershipFeeStrategy
    {
        public MembershipPlanType PlanType =>
            MembershipPlanType.VIP;

        public decimal CalculateFee(int months)
        {
            return MembershipFeeHelper.CalculateFee(
                1500000m,
                months);
        }
    }
}
