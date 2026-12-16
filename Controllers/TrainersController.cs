
using Microsoft.AspNetCore.Mvc;
using FitnessCenterManagement.Models;

namespace FitnessCenterManagement.Controllers
{
    public class TrainersController : Controller
    {
        private static readonly List<Trainer> _trainers = new();

        // Read
        public IActionResult Index()
        {
            return View(_trainers);
        }

        // Create - Display form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Create - Save trainer
        [HttpPost]
        public IActionResult Create(
            int id,
            string fullName,
            string specialization,
            string email)
        {
            try
            {
                if (_trainers.Any(t => t.Id == id))
                    throw new ArgumentException(
                        "Trainer ID already exists.");

                var trainer = new Trainer(
                    id,
                    fullName,
                    specialization,
                    email);

                _trainers.Add(trainer);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // Update - Display form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var trainer = _trainers.FirstOrDefault(t => t.Id == id);

            if (trainer == null)
                return NotFound();

            return View(trainer);
        }

        // Update - Save changes
        [HttpPost]
        public IActionResult Edit(
            int id,
            string fullName,
            string specialization,
            string email)
        {
            var trainer = _trainers.FirstOrDefault(t => t.Id == id);

            if (trainer == null)
                return NotFound();

            try
            {
                trainer.UpdateInformation(
                    fullName,
                    specialization,
                    email);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(trainer);
            }
        }

        // Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var trainer = _trainers.FirstOrDefault(t => t.Id == id);

            if (trainer == null)
                return NotFound();

            _trainers.Remove(trainer);

            return RedirectToAction(nameof(Index));
        }
    }
}
