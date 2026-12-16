
using FitnessCenterManagement.Models;
using FitnessCenterManagement.Services.Strategies;

namespace FitnessCenterManagement.Services
{
    public class MembershipFeeCalculator
    {
        private readonly Dictionary<MembershipPlanType, IMembershipFeeStrategy>
            _strategies;

        public MembershipFeeCalculator(
            IEnumerable<IMembershipFeeStrategy> strategies)
        {
            _strategies = strategies.ToDictionary(
                strategy => strategy.PlanType
            );
        }

        public decimal CalculateFee(
            MembershipPlanType planType,
            int months)
        {
            if (!_strategies.TryGetValue(planType, out var strategy))
            {
                throw new ArgumentException(
                    "Unsupported membership plan.");
            }

            return strategy.CalculateFee(months);
        }
    }
}
