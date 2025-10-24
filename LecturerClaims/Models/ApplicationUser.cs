using Microsoft.AspNetCore.Identity;

namespace LecturerClaims.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string Surname { get; set; }
       
        public string CellNumber { get; set; }
        public string Role { get; set; }
    }
}
