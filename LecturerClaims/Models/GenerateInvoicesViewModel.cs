namespace LecturerClaims.Models
{
    // This class is used to generate the invoices for the lecturers
    public class GenerateInvoicesViewModel
    {
        public List<UnpaidClaimViewModel> UnpaidClaims { get; set; }
        public List<Invoice> PaidInvoices { get; set; }

    }
    // This class is used to store the unpaid claims for the lecturers
    public class UnpaidClaimViewModel
    {
        public int LecturerId { get; set; }
        public decimal ClaimAmount { get; set; }
    }

}
