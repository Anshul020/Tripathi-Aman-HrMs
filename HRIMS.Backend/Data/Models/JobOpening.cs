using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HRIMS.Backend.Data.Models
{
    public class JobOpening
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public string Status { get; set; } = "Open"; // Open, Closed

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
    }
}
