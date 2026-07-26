using ComplaintPortal.Data;
using ComplaintPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintPortal.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        private bool IsAdmin() =>
            HttpContext.Session.GetString("UserRole") == "Admin";

        // GET: Admin Dashboard
        public IActionResult Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var complaints = _db.Complaints
                .Include(c => c.User)
                .OrderByDescending(c => c.SubmittedAt)
                .ToList();
            return View(complaints);
        }

        // GET: Respond to complaint
        public IActionResult Respond(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var complaint = _db.Complaints.Include(c => c.User).FirstOrDefault(c => c.Id == id);
            if (complaint == null) return NotFound();
            return View(complaint);
        }

        // POST: Respond to complaint
        [HttpPost]
        public IActionResult Respond(int id, string status, string adminResponse)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var complaint = _db.Complaints.Find(id);
            if (complaint == null) return NotFound();

            complaint.Status = status;
            complaint.AdminResponse = adminResponse;
            complaint.UpdatedAt = DateTime.Now;
            _db.SaveChanges();

            TempData["Success"] = "Response submitted!";
            return RedirectToAction("Dashboard");
        }
    }
}