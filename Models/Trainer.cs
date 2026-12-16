
using FitnessCenterManagement.Validators;

namespace FitnessCenterManagement.Models
{
    public class Trainer
    {
        public int Id { get; private set; }

        public string FullName { get; private set; }

        public string Specialization { get; private set; }

        public string Email { get; private set; }

        public Trainer(
            int id,
            string fullName,
            string specialization,
            string email)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Trainer ID must be greater than zero.");

            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException(
                    "Trainer name is required.");

            if (string.IsNullOrWhiteSpace(specialization))
                throw new ArgumentException(
                    "Trainer specialization is required.");

            EmailValidator.Validate(
                email,
                "Invalid trainer email.");

            Id = id;
            FullName = fullName;
            Specialization = specialization;
            Email = email;
        }

        public void UpdateEmail(string email)
        {
            EmailValidator.Validate(
                email,
                "Invalid trainer email.");

            Email = email;
        }

        public void UpdateInformation(
            string fullName,
            string specialization,
            string email)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException(
                    "Trainer name is required.");

            if (string.IsNullOrWhiteSpace(specialization))
                throw new ArgumentException(
                    "Trainer specialization is required.");

            EmailValidator.Validate(
                email,
                "Invalid trainer email.");

            FullName = fullName;
            Specialization = specialization;
            Email = email;
        }

    }
}
