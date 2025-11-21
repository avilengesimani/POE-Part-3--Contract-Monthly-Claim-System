using System.Linq;
using Microsoft.AspNetCore.Mvc;
using POE_Part_3.Models;
using Claim = POE_Part_3.Models.Claim;

namespace POE_Part_3.Controllers
{
    public class AdminController : Controller
    {
        // Share the same data for demo
        private List<Claim> Claims => ClaimsController.Claims;

        private User GetLoggedInUser()
        {
            var roleString = HttpContext.Session.GetString("UserRole") ?? "Coordinator";
            var role = Enum.Parse<UserRole>(roleString);
            return ClaimsController.Users.First(u => u.Role == role);
        }

        // Display all pending claims
        public IActionResult PendingClaims()
        {
            var pendingClaims = Claims
                .Where(c => c.Status == ClaimStatus.Pending)
                .ToList();
            return View(pendingClaims);
        }

        // Approve claim with automated rules
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var claim = Claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            var user = GetLoggedInUser();

            // Automated verification rules
            if (claim.HoursWorked > 160)
                return Content("Cannot approve: Hours exceed allowed limit (160).");

            if (claim.HourlyRate > 500)
                return Content("Cannot approve: Hourly rate exceeds allowed maximum (500).");

            // Workflow: Manager sends to HR
            if (user.Role == UserRole.Manager)
                claim.Status = ClaimStatus.ReadyForHR; // New status
            else
                claim.Status = ClaimStatus.Approved;

            return RedirectToAction("PendingClaims");
        }

        // Reject claim
        [HttpPost]
        public IActionResult Reject(int id)
        {
            var claim = Claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            claim.Status = ClaimStatus.Rejected;
            return RedirectToAction("PendingClaims");
        }
    }
}
