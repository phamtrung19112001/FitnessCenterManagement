
using System;
using FitnessCenterManagement.Validators;

namespace FitnessCenterManagement.Models
{
    public class Member
    {
        public int Id { get; private set; }

        public string FullName { get; private set; }

        public string Email { get; private set; }

        public MembershipPlan MembershipPlan { get; private set; }

        public DateTime StartDate { get; private set; }

        public DateTime EndDate { get; private set; }

        public bool IsActive =>
            DateTime.Today >= StartDate.Date &&
            DateTime.Today <= EndDate.Date;

        public Member(
            int id,
            string fullName,
            string email,
            MembershipPlan membershipPlan,
            DateTime startDate,
            DateTime endDate)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Member ID must be greater than zero.");

            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException(
                    "Member name is required.");

            EmailValidator.Validate(
                email,
                "Invalid email address.");

            if (membershipPlan == null)
                throw new ArgumentNullException(
                    nameof(membershipPlan));

            if (endDate.Date < startDate.Date)
                throw new ArgumentException(
                    "End date cannot be earlier than start date.");

            Id = id;
            FullName = fullName;
            Email = email;
            MembershipPlan = membershipPlan;
            StartDate = startDate;
            EndDate = endDate;
        }

        public void UpdateEmail(string email)
        {
            EmailValidator.Validate(
                email,
                "Invalid email address.");

            Email = email;
        }


        public void UpdateInformation(
            string fullName,
            string email,
            DateTime startDate,
            DateTime endDate)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Member name is required.");

            EmailValidator.Validate(
                email,
                "Invalid email address.");

            if (endDate.Date < startDate.Date)
                throw new ArgumentException(
                    "End date cannot be earlier than start date.");

            FullName = fullName;
            Email = email;
            StartDate = startDate;
            EndDate = endDate;
        }

    }
}
