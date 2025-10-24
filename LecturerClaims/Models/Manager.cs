using System.ComponentModel.DataAnnotations;

namespace LecturerClaims.Models
{
    public class Manager
    {
        // Represents the unique identifier for the manager
        [Key]
        public int ManagerId { get; set; }

        // Represents the first name of the manager
        [StringLength(100)]
        public string? FirstName { get; set; }

        // Represents the surname of the manager
        [StringLength(100)]
        public string? Surname { get; set; }

        // Represents the email address of the manager
        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        // Represents the cell phone number of the manager
        [StringLength(15)]
        public string? CellNumber { get; set; }

        // Represents whether the manager has submitted their details or not
        public bool IsDetailsSubmitted { get; set; }
    }
}
