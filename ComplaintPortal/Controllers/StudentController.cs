using ComplaintPortal.Data;
using ComplaintPortal.Models;
using ComplaintPortal.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintPortal.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;
        public StudentController(AppDbContext db) { _db = db; }

        private int? GetUserId() => HttpContext.Session.GetInt32("UserId");

        // GET: Student Dashboard
        public IActionResult Dashboard()
        {
            if (GetUserId() == null) return RedirectToAction("Login", "Account");
            var complaints = _db.Complaints
                .Where(c => c.UserId == GetUserId())
                .OrderByDescending(c => c.SubmittedAt)
                .ToList();
            return View(complaints);
        }

        // GET: Submit Complaint
        public IActionResult Submit()
        {
            if (GetUserId() == null) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST: Submit Complaint
        [HttpPost]
        public IActionResult Submit(ComplaintVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var complaint = new Complaint
            {
                Title = model.Title,
                Description = model.Description,
                Category = model.Category,
                UserId = GetUserId() ?? 0
            };

            _db.Complaints.Add(complaint);
            _db.SaveChanges();
            TempData["Success"] = "Complaint submitted successfully!";
            return RedirectToAction("Dashboard");
        }

        // GET: View single complaint
        public IActionResult Details(int id)
        {
            if (GetUserId() == null) return RedirectToAction("Login", "Account");
            var complaint = _db.Complaints.FirstOrDefault(c => c.Id == id && c.UserId == GetUserId());
            if (complaint == null) return NotFound();
            return View(complaint);
        }
    }
}