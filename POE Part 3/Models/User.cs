using System.ComponentModel.DataAnnotations;

namespace POE_Part_3.Models
{
    public enum UserRole
    {
        Lecturer,
        Coordinator,
        Manager
    }

    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = "";

        [Required]
        public string Password { get; set; } = ""; // For prototype only; hash passwords in production

        [Required]
        public UserRole Role { get; set; }
    }
}
