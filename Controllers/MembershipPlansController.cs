
using Microsoft.AspNetCore.Mvc;
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Controllers
{
    public class MembershipPlansController : Controller
    {
        private static readonly List<MembershipPlan> _plans = new()
        {
            new MembershipPlan(
                1, MembershipPlanType.Basic, 500000m, 8),

            new MembershipPlan(
                2, MembershipPlanType.Standard, 800000m, 16),

            new MembershipPlan(
                3, MembershipPlanType.VIP, 1500000m, 0)
        };

        public IActionResult Index()
        {
            return View(_plans);
        }
    }
}
