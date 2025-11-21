using System.ComponentModel.DataAnnotations;

namespace POE_Part_3.Models
{
    public class ClaimDocument
    {
        public int Id { get; set; }

        [Required]
        public int ClaimId { get; set; }

        [Required]
        public string FileName { get; set; } = "";

        [Required]
        public string FilePath { get; set; } = "";
    }
}
