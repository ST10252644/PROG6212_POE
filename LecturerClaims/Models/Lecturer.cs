using System.ComponentModel.DataAnnotations;

namespace LecturerClaims.Models
{
    public class Lecturer
    {
        [Key]
        public int LecturerId { get; set; }

        
        public string? FirstName { get; set; }

        public string? Surname { get; set; }

        [Required]
        [Display(Name = "Email Address")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; }

        
    }
}
