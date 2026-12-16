
namespace FitnessCenterManagement.Models
{
    public enum PaymentStatus
    {
        Pending,
        Completed,
        Failed,
        Refunded
    }

    public class Payment
    {
        public int Id { get; private set; }

        public Member Member { get; private set; }

        public decimal Amount { get; private set; }

        public DateTime PaymentDate { get; private set; }

        public PaymentStatus Status { get; private set; }

        public string TransactionCode { get; private set; }

        public Payment(
            int id,
            Member member,
            decimal amount,
            string transactionCode)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Payment ID must be greater than zero.");

            if (member == null)
                throw new ArgumentNullException(nameof(member));

            if (amount <= 0)
                throw new ArgumentException(
                    "Payment amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(transactionCode))
                throw new ArgumentException(
                    "Transaction code is required.");

            Id = id;
            Member = member;
            Amount = amount;
            TransactionCode = transactionCode;
            PaymentDate = DateTime.Now;
            Status = PaymentStatus.Pending;
        }

        public void CompletePayment()
        {
            if (Status != PaymentStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending payments can be completed.");

            Status = PaymentStatus.Completed;
        }

        public void FailPayment()
        {
            if (Status != PaymentStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending payments can be failed.");

            Status = PaymentStatus.Failed;
        }

        public void RefundPayment()
        {
            if (Status != PaymentStatus.Completed)
                throw new InvalidOperationException(
                    "Only completed payments can be refunded.");

            Status = PaymentStatus.Refunded;
        }
    }
}
