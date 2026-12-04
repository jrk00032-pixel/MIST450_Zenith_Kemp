using Zenith.Data;
using Zenith.Models;
using Microsoft.AspNetCore.Mvc;

namespace Zenith.Controllers
{
    public class ObservationController : Controller
    {
        private ObservationDbContext _context;

        public ObservationController(ObservationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? searchTerm, string? city,
    string? observationType, DateTime? observationDate)
        {
            var observations = _context.Observations.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                observations = observations.Where(o =>
                    o.Name.Contains(searchTerm) ||
                    (o.Description != null && o.Description.Contains(searchTerm)));
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                observations = observations.Where(o => o.City.Contains(city));
            }

            if (!string.IsNullOrWhiteSpace(observationType))
            {
                observations = observations.Where(o =>
                    o.ObservationType.Contains(observationType));
            }

            if (observationDate.HasValue)
            {
                observations = observations.Where(o =>
                    o.ObservationDate.Date == observationDate.Value.Date);
            }

            ViewData["searchTerm"] = searchTerm;
            ViewData["city"] = city;
            ViewData["observationType"] = observationType;
            ViewData["observationDate"] = observationDate?.ToString("yyyy-MM-dd");

            return View(observations.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Observation observationObj)
        {
            if (ModelState.IsValid)
            {
                _context.Observations.Add(observationObj);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(observationObj);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var observationObj = _context.Observations.Find(id);

            if (observationObj == null)
            {
                return NotFound();
            }

            return View(observationObj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Observation observationObj)
        {
            if (ModelState.IsValid)
            {
                _context.Observations.Update(observationObj);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(observationObj);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var observationObj = _context.Observations.Find(id);

            if (observationObj == null)
            {
                return NotFound();
            }

            return View(observationObj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Observation observationObj)
        {
            var existingObservation = _context.Observations.Find(observationObj.ObservationId);

            if (existingObservation == null)
            {
                return NotFound();
            }

            _context.Observations.Remove(existingObservation);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}