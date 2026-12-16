
namespace FitnessCenterManagement.Models
{
    public class Booking
    {
        public int Id { get; private set; }

        public Member Member { get; private set; }

        public FitnessClass FitnessClass { get; private set; }

        public DateTime BookingDate { get; private set; }

        public bool IsCancelled { get; private set; }

        public Booking(
            int id,
            Member member,
            FitnessClass fitnessClass)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Booking ID must be greater than zero.");

            if (member == null)
                throw new ArgumentNullException(nameof(member));

            if (fitnessClass == null)
                throw new ArgumentNullException(nameof(fitnessClass));

            if (!member.IsActive)
                throw new InvalidOperationException(
                    "Membership is not active.");

            if (fitnessClass.IsCancelled)
                throw new InvalidOperationException(
                    "This class has been cancelled.");

            if (fitnessClass.IsFull)
                throw new InvalidOperationException(
                    "This class is full.");

            Member = member;
            FitnessClass = fitnessClass;
            BookingDate = DateTime.Now;
            IsCancelled = false;
            Id = id;

            fitnessClass.AddBooking();
        }

        public void Cancel()
        {
            if (IsCancelled)
                throw new InvalidOperationException(
                    "Booking is already cancelled.");

            IsCancelled = true;
            FitnessClass.RemoveBooking();
        }
    }
}
