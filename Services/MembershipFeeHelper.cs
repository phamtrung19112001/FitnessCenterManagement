
namespace FitnessCenterManagement.Services
{
    public static class MembershipFeeHelper
    {
        public static decimal CalculateFee(
            decimal monthlyFee,
            int months)
        {
            if (months <= 0)
            {
                throw new ArgumentException(
                    "Membership duration must be greater than zero.");
            }

            decimal totalFee = monthlyFee * months;

            decimal discountRate = months switch
            {
                >= 12 => 0.15m,
                >= 6 => 0.10m,
                >= 3 => 0.05m,
                _ => 0m
            };

            return totalFee * (1 - discountRate);
        }
    }
}
