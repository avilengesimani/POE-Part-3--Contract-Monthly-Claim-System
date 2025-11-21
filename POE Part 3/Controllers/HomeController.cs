using Microsoft.AspNetCore.Mvc;
using POE_Part_3.Models;

namespace POE_Part_3.Controllers
{
    public class HomeController : Controller
    {
        // Display role selector
        [HttpGet]
        public IActionResult SelectRole()
        {
            return View();
        }

        // Handle form submission
        [HttpPost]
        public IActionResult SelectRole(UserRole role)
        {
            // ? Save selected role in session
            HttpContext.Session.SetString("UserRole", role.ToString());
            TempData["SelectedRole"] = role.ToString();

            // ? Redirect based on role
            return role switch
            {
                UserRole.Lecturer => RedirectToAction("SubmitClaim", "Claims"),
                UserRole.Coordinator => RedirectToAction("PendingClaims", "Admin"),
                UserRole.Manager => RedirectToAction("PendingClaims", "Admin"),
                _ => RedirectToAction("SelectRole")
            };
        }
    }
}
