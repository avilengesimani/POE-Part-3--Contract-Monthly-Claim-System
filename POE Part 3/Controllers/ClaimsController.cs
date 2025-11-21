using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using POE_Part_3.Models;
using Claim = POE_Part_3.Models.Claim;

namespace POE_Part_3.Controllers
{
    public class ClaimsController : Controller
    {
        // In-memory demo data
        public static List<User> Users = new List<User>
        {
            new User { Id = 1, Username = "lecturer1", Password = "pass", Role = UserRole.Lecturer },
            new User { Id = 2, Username = "coord1", Password = "pass", Role = UserRole.Coordinator },
            new User { Id = 3, Username = "manager1", Password = "pass", Role = UserRole.Manager }
        };

        public static List<Claim> Claims = new List<Claim>();

        private User GetLoggedInUser()
        {
            var roleString = HttpContext.Session.GetString("UserRole") ?? "Lecturer";
            var role = Enum.Parse<UserRole>(roleString);
            return ClaimsController.Users.First(u => u.Role == role);
        }


        [HttpGet]
        public IActionResult SubmitClaim()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitClaim(Claim model, IFormFile? document)
        {
            var user = GetLoggedInUser();

            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                // ✅ Handle file upload if included
                if (document != null && document.Length > 0)
                {
                    var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx" };
                    var ext = Path.GetExtension(document.FileName).ToLower();

                    if (!allowedExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("", "Only PDF, DOCX, and XLSX files are allowed.");
                        return View(model);
                    }

                    if (document.Length > 2_000_000)
                    {
                        ModelState.AddModelError("", "File too large. Maximum size is 2 MB.");
                        return View(model);
                    }

                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = $"{Guid.NewGuid()}{ext}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        document.CopyTo(stream);
                    }

                    // ✅ Add document info to claim
                    model.Documents.Add(new ClaimDocument
                    {
                        FileName = document.FileName,
                        FilePath = $"/uploads/{uniqueFileName}"
                    });
                }

                // ✅ Save claim to in-memory list
                model.Id = Claims.Any() ? Claims.Max(c => c.Id) + 1 : 1;
                model.LecturerId = user.Id;
                model.Status = ClaimStatus.Pending;
                model.SubmittedDate = DateTime.Now;

                Claims.Add(model);

                TempData["SuccessMessage"] = "Your claim has been submitted successfully!";
                return RedirectToAction("MyClaims");
            }
            catch (Exception ex)
            {
                // Graceful error handling
                ModelState.AddModelError("", "An unexpected error occurred while submitting your claim. Please try again.");
                Console.WriteLine(ex.Message);
                return View(model);
            }
        }

        public IActionResult MyClaims()
        {
            var user = GetLoggedInUser();
            var myClaims = Claims.Where(c => c.LecturerId == user.Id).ToList();
            return View(myClaims);
        }

        public IActionResult Details(int id)
        {
            var claim = Claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            return View(claim);
        }
    }
}
