using LecturerClaims.Models;
using LecturerClaims.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace LecturerClaims.Controllers
{
    [Authorize(Roles = "Lecturer")]
    public class LecturerClaimsController : Controller
    {
        private readonly ClaimService _claimService;
        private readonly FileUploadService _fileUploadService;
        private readonly LecturerClaimsDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        
        // Injecting necessary services into the controller
        public LecturerClaimsController(ClaimService claimService, FileUploadService fileUploadService, LecturerClaimsDbContext context,  IWebHostEnvironment webHostEnvironment)
        {
            _claimService = claimService;
            _fileUploadService = fileUploadService ?? throw new ArgumentNullException(nameof(fileUploadService));
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: LecturerClaims/Create
        // Displays the create claim form
        public IActionResult Create()
        {
            return View();
        }


        public IActionResult SearchLecturer(int? lecturerId)
        {
            if (lecturerId == null)
            {
                return View();
            }

            // Fetch the lecturer from the database based on the ID
            var lecturer = _context.Lecturers
                                    .FirstOrDefault(l => l.LecturerId == lecturerId);

            // Return the lecturer data if found, otherwise null
            if (lecturer != null)
            {
                return RedirectToAction("AddClaim", new { lecturerId = lecturer.LecturerId, hourlyRate = lecturer.HourlyRate });
            }

            return View();
        }

        public IActionResult AddClaim(int? lecturerId)
        {
            if (lecturerId == null)
            {
                // Handle the case where the lecturerId is not provided.
                return RedirectToAction("Error"); // Redirect to an error page or some other action.
            }

            // Get the lecturer data based on lecturerId
            var lecturer = _context.Lecturers.FirstOrDefault(l => l.LecturerId == lecturerId);

            if (lecturer == null)
            {
                // Handle the case where the lecturer is not found.
                return RedirectToAction("Error"); // Redirect to an error page or some other action.
            }

            // Pass the data to the view using ViewBag
            ViewBag.HourlyRate = lecturer.HourlyRate;
            ViewBag.LecturerId = lecturer.LecturerId;

            // Return the AddClaim view with the lecturer's data
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddClaim(Claim claim, IFormFile supportingDocument)
        {
            // Check if the lecturer exists
            var lecturer = await _context.Lecturers.FirstOrDefaultAsync(l => l.LecturerId == claim.LecturerId);

            if (lecturer == null)
            {
                ModelState.AddModelError("", "Lecturer not found.");
                return View(claim);
            }

            // Calculate the claim amount based on hours worked and hourly rate
            claim.ClaimAmount = claim.HoursWorked * lecturer.HourlyRate;

            // Upload the supporting document if provided, and store the URL
            if (supportingDocument != null && supportingDocument.Length > 0)
            {
                claim.SupportingDocument = await _fileUploadService.UploadFileAsync(supportingDocument);
            }

            // Set additional properties
            claim.LecturerId = lecturer.LecturerId;
            claim.HourlyRate = lecturer.HourlyRate;
            claim.SubmittedDate = DateTime.Now;

            // **Automatic Validation**
            // Define thresholds for approval
            decimal maxAllowedAmount = 5000m; // Example threshold for claim amount
            decimal maxAllowedHours = 40m;   // Example threshold for hours worked

            if (claim.ClaimAmount <= maxAllowedAmount && claim.HoursWorked <= maxAllowedHours)
            {
                claim.Status = "Approved"; // Automatically approve if within thresholds
            }
            else
            {
                claim.Status = "Pending"; // Mark as pending for manual review
            }

            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Claim submitted successfully!";
            return RedirectToAction("SearchLecturer");
        }






        // GET: LecturerClaims/Track?lecturerId={lecturerId}
        // Displays the claims for a specific lecturer
        [HttpGet]
        public async Task<IActionResult> Track(int? lecturerId)
        {
            if (lecturerId == null)
            {
                return View(Enumerable.Empty<Claim>());
            }

            var claims = await _claimService.GetAllClaimsAsync();
            var lecturerClaims = claims.Where(c => c.LecturerId == lecturerId).ToList();

            return View(lecturerClaims);
        }

        
       

        
        // GET: LecturerClaims/Index
        // Displays all the claims
        public async Task<IActionResult> Index()
        {
            // Fetching all claims to display
            var claims = await _claimService.GetAllClaimsAsync();
            return View(claims);
        }

        
       

        // GET: LecturerClaims/TrackLecturer
        // Displays lecturer details and claims
        [HttpGet]
        public async Task<IActionResult> TrackLecturer(int? lecturerId)
        {
            if (lecturerId == null)
            {
                return View(Enumerable.Empty<Claim>());
            }

            var claims = await _claimService.GetAllClaimsAsync();
            var lecturerClaims = claims.Where(c => c.LecturerId == lecturerId).ToList();

            return View(lecturerClaims);
        }
    }
}
