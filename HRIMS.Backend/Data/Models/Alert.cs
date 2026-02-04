using System;
using System.ComponentModel.DataAnnotations;

namespace HRIMS.Backend.Data.Models
{
    public class Alert
    {
        public int Id { get; set; }

        public string Type { get; set; } = string.Empty; // Contract, Performance, Attrition

        public string Message { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;
    }
}
