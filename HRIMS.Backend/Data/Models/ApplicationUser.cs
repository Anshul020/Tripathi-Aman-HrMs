using Microsoft.AspNetCore.Identity;

namespace HRIMS.Backend.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
