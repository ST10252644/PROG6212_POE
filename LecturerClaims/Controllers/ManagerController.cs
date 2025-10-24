using LecturerClaims.Models;
using LecturerClaims.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace LecturerClaims.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly ClaimService _claimService;
        private readonly ILogger<ManagerController> _logger;
        

        // Constructor to initialize the ClaimService dependency
        public ManagerController(ClaimService claimService, ILogger<ManagerController> logger)
        {
            _claimService = claimService;
            _logger = logger;
            

        }

        // GET: /Manager/Index
        // Displays the pending claims
        public async Task<IActionResult> Index()
        {
            try
            {
                var claims = await _claimService.GetAllClaimsAsync();
                var pendingClaims = claims.Where(c => c.Status == "Pending").ToList();
                return View(pendingClaims);
            }
            catch
            {
                return View("Error");
            }
        }

       

        // POST: /Manager/Reject
        // Rejects a claim by updating its status to "Rejected"
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                var claim = await _claimService.GetClaimByIdAsync(id);
                if (claim != null)
                {
                    claim.Status = "Rejected";
                    await _claimService.UpdateClaimAsync(claim);
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View("Error");
            }
        }

        

        // GET: /Manager/ManagerTables
        // Displays the list of managers
        public async Task<IActionResult> ManagerTables()
        {
            try
            {
                var managers = await _claimService.GetAllManagersAsync();
                return View(managers);
            }
            catch
            {
                return View("Error");
            }
        }

        // POST: /Manager/Approve
        // Approves a claim by updating its status to "Approved"
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var claim = await _claimService.GetClaimByIdAsync(id);
                if (claim != null)
                {
                    var lecturer = await _claimService.GetLecturerByIdAsync(claim.LecturerId);
                    // Simple claim validation
                    if (_claimService.ValidateClaim(claim))
                    {
                        claim.Status = "Approved";
                        await _claimService.UpdateClaimAsync(claim);

                        // Create a new Approval entry
                        var approval = new Approval
                        {
                            LecturerId = claim.LecturerId,
                            ClaimId = claim.ClaimId,
                            ClaimAmount = claim.ClaimAmount,
                            LecturerName = lecturer.FirstName, 
                            Status = "Not Paid", 
                            DateOfClaim = claim.SubmittedDate // Date when the claim was submitted
                        };

                        // Save the approval to the database
                        await _claimService.AddApprovalAsync(approval);

                        NotifyClaimStatusChange(id, "Approved");
                    }
                    else
                    {
                        // Optionally, handle invalid claim (e.g., reject or notify the user)
                        claim.Status = "Rejected";
                        await _claimService.UpdateClaimAsync(claim);
                        NotifyClaimStatusChange(id, "Rejected");
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View("Error");
            }
        }

        public void NotifyClaimStatusChange(int claimId, string status)
        {
            // Log the status change of the claim
            _logger.LogInformation($"Claim {claimId} has been {status}.");
        }

    }
}
