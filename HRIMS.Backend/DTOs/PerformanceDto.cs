using System;

namespace HRIMS.Backend.DTOs
{
    public class PerformanceReviewDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string ReviewerId { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string ReviewPeriod { get; set; } = string.Empty;
    }

    public class CreatePerformanceReviewDto
    {
        public int EmployeeId { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string ReviewPeriod { get; set; } = string.Empty;
    }
}
