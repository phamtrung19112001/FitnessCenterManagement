
using Microsoft.AspNetCore.Mvc;
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Controllers
{
    public class FitnessClassesController : Controller
    {
        private static readonly List<FitnessClass> _classes = new();
        public static List<FitnessClass> Classes => _classes;
        private static readonly List<Trainer> _trainers = new()
        {
            new Trainer(
                1,
                "Phạm Nguyễn Thanh Trung",
                "Beginner",
                "trung@example.com"),

            new Trainer(
                2,
                "Nguyen Van A",
                "Yoga",
                "trainerA@example.com")
        };

        public IActionResult Index()
        {
            return View(_classes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Trainers = _trainers;
            return View();
        }

        [HttpPost]
        public IActionResult Create(
            string className,
            int trainerId,
            DateTime startTime,
            DateTime endTime,
            int capacity)
        {
            var trainer = _trainers.FirstOrDefault(
                t => t.Id == trainerId);

            if (trainer == null)
            {
                ModelState.AddModelError(
                    "trainerId", "Please select a valid trainer.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Trainers = _trainers;
                return View();
            }

            try
            {
                int newId = _classes.Count == 0
                    ? 1
                    : _classes.Max(c => c.Id) + 1;

                var fitnessClass = new FitnessClass(
                    newId,
                    className,
                    trainer!,
                    startTime,
                    endTime,
                    capacity);

                _classes.Add(fitnessClass);

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Trainers = _trainers;
                return View();
            }
        }
    }
}
