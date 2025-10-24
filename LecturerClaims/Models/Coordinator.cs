using System.ComponentModel.DataAnnotations;

namespace LecturerClaims.Models
{
   
// This class represents a Coordinator entity in the system.
    public class Coordinator
    {
        [Key]
        public int CoordinatorId { get; set; }

        // The name of the coordinator.
        public string? CoordinatorName { get; set; }

        // The surname of the coordinator.
        public string? Surname { get; set; }

        [EmailAddress]
        // The email address of the coordinator.
        public string? Email { get; set; }

        // The cell phone number of the coordinator.
        public string? CellNumber { get; set; }

        // Indicates whether the coordinator's details have been submitted.
        public bool IsDetailsSubmitted { get; set; }
    }
}
