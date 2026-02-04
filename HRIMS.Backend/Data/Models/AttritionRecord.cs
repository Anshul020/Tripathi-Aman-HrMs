using System;
using System.ComponentModel.DataAnnotations;

namespace HRIMS.Backend.Data.Models
{
    public class AttritionRecord
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; } // Keep reference or snapshot data? FK is fine if we keep resigned employees.

        public DateTime ExitDate { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string DepartmentAtExit { get; set; } = string.Empty; // Snapshot in case dept changes
    }
}
