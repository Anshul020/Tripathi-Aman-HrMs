using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HRIMS.Backend.Data.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<JobOpening> JobOpenings { get; set; } = new List<JobOpening>();
    }
}
