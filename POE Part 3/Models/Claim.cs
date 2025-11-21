using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace POE_Part_3.Models
{
    // ✅ Updated enum with ReadyForHR for Manager workflow
    public enum ClaimStatus
    {
        Pending,
        Approved,
        Rejected,
        ReadyForHR
    }

    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public int LecturerId { get; set; }

        [Range(1, 200)]
        public int HoursWorked { get; set; }

        [Range(100, 1000)]
        public decimal HourlyRate { get; set; }

        public string? Notes { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        public List<ClaimDocument> Documents { get; set; } = new();
    }
}
