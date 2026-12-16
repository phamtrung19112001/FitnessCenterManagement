using FitnessCenterManagement.Events;
namespace FitnessCenterManagement.Models
{
    public class FitnessClass
    {
        public int Id { get; private set; }

        public string ClassName { get; private set; }

        public Trainer Trainer { get; private set; }

        public DateTime StartTime { get; private set; }

        public DateTime EndTime { get; private set; }

        public int Capacity { get; private set; }

        public int BookedCount { get; private set; }

        public bool IsCancelled { get; private set; }

        public bool IsFull => BookedCount >= Capacity;

        public FitnessClass(
            int id,
            string className,
            Trainer trainer,
            DateTime startTime,
            DateTime endTime,
            int capacity)
        {
            if (id <= 0)
                throw new ArgumentException("Class ID must be greater than zero.");

            if (string.IsNullOrWhiteSpace(className))
                throw new ArgumentException("Class name is required.");

            if (trainer == null)
                throw new ArgumentNullException(nameof(trainer));

            if (endTime <= startTime)
                throw new ArgumentException("End time must be after start time.");

            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            Id = id;
            ClassName = className;
            Trainer = trainer;
            StartTime = startTime;
            EndTime = endTime;
            Capacity = capacity;
            BookedCount = 0;
            IsCancelled = false;
        }

        public void AddBooking()
        {
            if (IsCancelled)
                throw new InvalidOperationException("This class has been cancelled.");

            if (IsFull)
                throw new InvalidOperationException("This class is full.");

            BookedCount++;
        }

        public void RemoveBooking()
        {
            if (BookedCount > 0)
                BookedCount--;
        }


        public void Cancel(string reason)
        {
            if (IsCancelled)
                throw new InvalidOperationException(
                    "This class is already cancelled.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "Cancellation reason is required.");

            IsCancelled = true;

            var eventData = new ClassCancelledEvent(
                Id,
                ClassName,
                DateTime.Now,
                reason
            );

            ClassCancelled?.Invoke(this, eventData);
        }

        public event EventHandler<ClassCancelledEvent>? ClassCancelled;
    }
}