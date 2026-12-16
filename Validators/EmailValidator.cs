
namespace FitnessCenterManagement.Validators
{
    public static class EmailValidator
    {
        public static void Validate(
            string email,
            string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                !email.Contains("@"))
            {
                throw new ArgumentException(errorMessage);
            }
        }
    }
}
