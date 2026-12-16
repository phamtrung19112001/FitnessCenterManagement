
namespace FitnessCenterManagement.Models
{
    public enum MembershipPlanType
    {
        Basic = 1,
        Standard = 2,
        VIP = 3
    }

    public class MembershipPlan
    {
        public int Id { get; private set; }

        public MembershipPlanType PlanType { get; private set; }

        public decimal MonthlyFee { get; private set; }

        public int MaxClasses { get; private set; }

        public MembershipPlan(
            int id,
            MembershipPlanType planType,
            decimal monthlyFee,
            int maxClasses)
        {
            if (id <= 0)
                throw new ArgumentException("Plan ID must be greater than zero.");

            if (monthlyFee <= 0)
                throw new ArgumentException("Monthly fee must be greater than zero.");

            if (maxClasses < 0)
                throw new ArgumentException("Maximum classes cannot be negative.");

            if (!Enum.IsDefined(typeof(MembershipPlanType), planType))
                throw new ArgumentException("Invalid membership plan type.");

            if (planType == MembershipPlanType.VIP && maxClasses != 0)
                throw new ArgumentException("VIP plan must have unlimited classes.");

            if (planType != MembershipPlanType.VIP && maxClasses == 0)
                throw new ArgumentException("Only VIP plan can have unlimited classes.");

            Id = id;
            PlanType = planType;
            MonthlyFee = monthlyFee;
            MaxClasses = maxClasses;
        }

        public bool HasUnlimitedClasses()
        {
            return PlanType == MembershipPlanType.VIP;
        }
    }
}
