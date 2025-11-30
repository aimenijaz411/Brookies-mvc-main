using Microsoft.AspNetCore.Identity;
namespace Brookies.Models

{
    public class ApplicationUser : IdentityUser
    {
        public DateTime? DateOfBirth { 
            get;
            set;
        }
    }
}
