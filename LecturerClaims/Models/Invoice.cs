using System.ComponentModel.DataAnnotations;

namespace LecturerClaims.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        public int LecturerId { get; set; }

        public string LecturerName { get; set; }

        [Required]
        public decimal TotalClaimAmount { get; set; }

        public DateTime GeneratedDate { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Not paid"; 

        public DateTime? PaymentDate { get; set; }
    }
}
