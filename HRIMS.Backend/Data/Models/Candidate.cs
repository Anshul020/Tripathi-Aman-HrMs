using System;
using System.ComponentModel.DataAnnotations;

namespace HRIMS.Backend.Data.Models
{
    public class Candidate
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public int JobOpeningId { get; set; }
        public JobOpening? JobOpening { get; set; }

        public string Status { get; set; } = "Applied"; // Applied, Interview, Offer, Hired, Rejected
        
        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;
    }
}
