using System;
using System.ComponentModel.DataAnnotations;

namespace HRIMS.Backend.Data.Models
{
    public class PerformanceReview
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public string ReviewerId { get; set; } = string.Empty; // ApplicationUser ID (Manager/HR)
        
        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;

        [Range(1, 5)]
        public int Rating { get; set; } // 1-5

        public string Comments { get; set; } = string.Empty;
        
        public string ReviewPeriod { get; set; } = string.Empty; // e.g., "Q1 2024"
    }
}
