using System;

namespace HRIMS.Backend.DTOs
{
    public class JobOpeningDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    public class CandidateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int JobOpeningId { get; set; }
        public string? JobTitle { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedDate { get; set; }
    }

    public class CreateJobOpeningDto
    {
        public string Title { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }

    public class CreateCandidateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int JobOpeningId { get; set; }
    }
}
