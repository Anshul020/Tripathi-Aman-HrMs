using System.Collections.Generic;

namespace HRIMS.Backend.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalEmployees { get; set; }
        public int NewHiresMonth { get; set; }
        public double AttritionRate { get; set; }
        public double AveragePerformance { get; set; }
    }

    public class AttritionReportDto
    {
        public string Department { get; set; } = string.Empty;
        public int LeftCount { get; set; }
        public double Rate { get; set; }
    }
}
