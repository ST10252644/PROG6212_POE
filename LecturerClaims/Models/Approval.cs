using System.ComponentModel.DataAnnotations;


namespace LecturerClaims.Models
{
    public class Approval
    {
        [Key]
        public int ApprovalId { get; set; }

        public int LecturerId { get; set; }

        
        public int ClaimId { get; set; }
        public decimal ClaimAmount { get; set; }
    
  
        public string LecturerName { get; set; }

        public string Status { get; set; } = "Not Paid";

       
       
        public DateTime DateOfClaim { get; set; }
    }
}
