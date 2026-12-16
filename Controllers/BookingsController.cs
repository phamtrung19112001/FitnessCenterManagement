
using Microsoft.AspNetCore.Mvc;
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Controllers
{
    public class BookingsController : Controller
    {
        private static readonly List<Booking> _bookings = new();

        public IActionResult Index()
        {
            return View(_bookings);
        }

        // Create Booking
        [HttpGet]
        public IActionResult Create()
        {
            LoadViewData();
            return View();
        }

        [HttpPost]
        public IActionResult Create(int memberId, int fitnessClassId)
        {
            LoadViewData();

            var member = MembersController.Members
                .FirstOrDefault(m => m.Id == memberId);

            var fitnessClass = FitnessClassesController.Classes
                .FirstOrDefault(c => c.Id == fitnessClassId);

            if (member == null)
            {
                ViewBag.Error = "Member not found.";
                return View();
            }

            if (fitnessClass == null)
            {
                ViewBag.Error = "Fitness class not found.";
                return View();
            }

            try
            {
                // Check membership status
                if (!member.IsActive)
                    throw new InvalidOperationException(
                        "Membership is not active.");

                // Check membership class limit
                int currentBookings = _bookings.Count(b =>
                    b.Member.Id == memberId &&
                    !b.IsCancelled);

                int maxClasses = member.MembershipPlan.MaxClasses;

                if (maxClasses > 0 && currentBookings >= maxClasses)
                    throw new InvalidOperationException(
                        "Member has reached the membership class limit.");

                // Check overlapping bookings
                bool hasOverlap = _bookings.Any(b =>
                    b.Member.Id == memberId &&
                    !b.IsCancelled &&
                    !b.FitnessClass.IsCancelled &&
                    fitnessClass.StartTime < b.FitnessClass.EndTime &&
                    b.FitnessClass.StartTime < fitnessClass.EndTime);

                if (hasOverlap)
                    throw new InvalidOperationException(
                        "Member already has another booking at this time.");

                // Create booking
                int newId = _bookings.Count == 0
                    ? 1
                    : _bookings.Max(b => b.Id) + 1;

                var booking = new Booking(
                    newId,
                    member,
                    fitnessClass);

                _bookings.Add(booking);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // Cancel Booking
        [HttpPost]
        public IActionResult Cancel(int id)
        {
            var booking = _bookings.FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound();

            try
            {
                booking.Cancel();
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException)
            {
                return RedirectToAction(nameof(Index));
            }
        }

        private void LoadViewData()
        {
            ViewBag.Members = MembersController.Members
                .Where(m => m.IsActive)
                .ToList();

            ViewBag.FitnessClasses = FitnessClassesController.Classes
                .Where(c => !c.IsCancelled && !c.IsFull)
                .ToList();
        }
    }
}
