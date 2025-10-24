using System.ComponentModel.DataAnnotations;

namespace LecturerClaims.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        
        public int LecturerId { get; set; }

        [Required]
        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Hours Worked must be greater than 0.")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        [Display(Name = "Supporting Document")]
        public string? SupportingDocument { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; } = "Pending";

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        public decimal ClaimAmount {get; set; }

        
    }

}
