using System.Linq;
using Microsoft.AspNetCore.Mvc;
using POE_Part_3.Models;

namespace POE_Part_3.Controllers
{
    public class HRController : Controller
    {
        // Show all lecturers (read-only)
        public IActionResult ManageLecturers()
        {
            var lecturers = ClaimsController.Users
                .Where(u => u.Role == UserRole.Lecturer)
                .ToList();

            return View(lecturers);
        }

        // Generate report of approved claims for HR
        public IActionResult GenerateReport()
        {
            var approvedClaims = ClaimsController.Claims
                .Where(c => c.Status == ClaimStatus.Approved) // Only approved claims
                .ToList();

            // Calculate total payout
            ViewBag.TotalPayout = approvedClaims.Sum(c => c.HoursWorked * c.HourlyRate);

            return View(approvedClaims);
        }
    }
}
