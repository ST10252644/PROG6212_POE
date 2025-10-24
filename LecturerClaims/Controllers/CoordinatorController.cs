using LecturerClaims.Models;
using LecturerClaims.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace LecturerClaims.Controllers
{
    //[Authorize(Roles = "Coordinator")]
    public class CoordinatorController : Controller
    {
        private readonly ClaimService _claimService;
        private readonly ILogger<CoordinatorController> _logger;


        // Constructor that initializes the ClaimService
        public CoordinatorController(ClaimService claimService, ILogger<CoordinatorController> logger)
        {
            _claimService = claimService;
            _logger = logger;

        }

        // Retrieves all pending claims and displays them in the Index view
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

        

        // Rejects a claim with the specified ID and updates its status to "Rejected"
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



        // Retrieves all approvals and displays them in the ViewApprovals view
        public async Task<IActionResult> ViewApprovals()
        {
            try
            {
                var approvals = await _claimService.GetAllApprovalsAsync();
                return View(approvals);
            }
            catch
            {
                return View("Error");
            }
        }

        // Retrieves all coordinators and displays them in the CoordinatorTables view
        public async Task<IActionResult> CoordinatorTables()
        {
            try
            {
                var coordinators = await _claimService.GetAllCoordinatorsAsync();
                return View(coordinators);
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
                            DateOfClaim = claim.SubmittedDate 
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
