using Microsoft.AspNetCore.Identity;

namespace WorkControl.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}