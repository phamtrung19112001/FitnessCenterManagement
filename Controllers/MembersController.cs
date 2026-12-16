
using Microsoft.AspNetCore.Mvc;
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Controllers
{
    public class MembersController : Controller
    {
        private static readonly List<Member> _members = new();
        public static List<Member> Members => _members;

        public IActionResult Index()
        {
            return View(_members);
        }

        // Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(
            int id,
            string fullName,
            string email,
            MembershipPlanType planType,
            DateTime startDate,
            DateTime endDate)
        {
            try
            {
                if (_members.Any(m => m.Id == id))
                    throw new ArgumentException("Member ID already exists.");

                var plan = CreateMembershipPlan(planType);

                var member = new Member(
                    id,
                    fullName,
                    email,
                    plan,
                    startDate,
                    endDate);

                _members.Add(member);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var member = _members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            return View(member);
        }

        [HttpPost]
        public IActionResult Edit(
            int id,
            string fullName,
            string email,
            DateTime startDate,
            DateTime endDate)
        {
            var member = _members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            try
            {
                member.UpdateInformation(
                    fullName,
                    email,
                    startDate,
                    endDate);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(member);
            }
        }

        // Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var member = _members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            _members.Remove(member);

            return RedirectToAction(nameof(Index));
        }

        // Membership Plan Factory
        private MembershipPlan CreateMembershipPlan(
            MembershipPlanType planType)
        {
            return planType switch
            {
                MembershipPlanType.Basic =>
                    new MembershipPlan(1, planType, 500000m, 8),

                MembershipPlanType.Standard =>
                    new MembershipPlan(2, planType, 800000m, 16),

                MembershipPlanType.VIP =>
                    new MembershipPlan(3, planType, 1500000m, 0),

                _ => throw new ArgumentException(
                    "Invalid membership plan.")
            };
        }
    }
}
