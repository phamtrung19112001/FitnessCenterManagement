
using Microsoft.AspNetCore.Mvc;
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Controllers
{
    public class PaymentsController : Controller
    {
        private static readonly List<Payment> _payments = new();

        // Display payment list
        public IActionResult Index()
        {
            return View(_payments);
        }

        // Create payment
        [HttpGet]
        public IActionResult Create()
        {
            LoadViewData();
            return View();
        }

        [HttpPost]
        public IActionResult Create(
            int memberId,
            decimal amount,
            string transactionCode)
        {
            LoadViewData();

            var member = MembersController.Members
                .FirstOrDefault(m => m.Id == memberId);

            if (member == null)
            {
                ViewBag.Error = "Member not found.";
                return View();
            }

            try
            {
                if (!member.IsActive)
                    throw new InvalidOperationException(
                        "Member membership is not active.");

                int newId = _payments.Count == 0
                    ? 1
                    : _payments.Max(p => p.Id) + 1;

                var payment = new Payment(
                    newId,
                    member,
                    amount,
                    transactionCode
                );

                _payments.Add(payment);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // Complete payment
        [HttpPost]
        public IActionResult Complete(int id)
        {
            var payment = _payments
                .FirstOrDefault(p => p.Id == id);

            if (payment == null)
                return NotFound();

            payment.CompletePayment();

            return RedirectToAction(nameof(Index));
        }

        // Load members for dropdown
        private void LoadViewData()
        {
            ViewBag.Members = MembersController.Members
                .ToList();
        }
    }
}
