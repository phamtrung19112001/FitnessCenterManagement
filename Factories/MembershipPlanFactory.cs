
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Factories
{
    public class MembershipPlanFactory
    {
        public MembershipPlan CreatePlan(
            MembershipPlanType planType,
            int id)
        {
            return planType switch
            {
                MembershipPlanType.Basic =>
                    new MembershipPlan(
                        id,
                        MembershipPlanType.Basic,
                        500000m,
                        8),

                MembershipPlanType.Standard =>
                    new MembershipPlan(
                        id,
                        MembershipPlanType.Standard,
                        800000m,
                        16),

                MembershipPlanType.VIP =>
                    new MembershipPlan(
                        id,
                        MembershipPlanType.VIP,
                        1500000m,
                        0),

                _ => throw new ArgumentException(
                    "Unsupported membership plan type.")
            };
        }
    }
}
