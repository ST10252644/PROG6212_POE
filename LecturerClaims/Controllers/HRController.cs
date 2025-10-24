using Microsoft.AspNetCore.Mvc;
using LecturerClaims.Models;
using LecturerClaims.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace LecturerClaims.Controllers
{
    [Authorize(Roles = "Hr")]
    public class HRController : Controller
    {
        private readonly LecturerClaimsDbContext _context;
        private readonly ILogger<HRController> _logger;

        public HRController(LecturerClaimsDbContext context, ILogger<HRController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Method to display the HR dashboard view
        public IActionResult Dashboard()
        {
            return View();
        }

        // Method to add a new lecturer
        [HttpPost]
        public IActionResult AddLecturer(Lecturer lecturer)
        {
            if (ModelState.IsValid)
            {
                _context.Lecturers.Add(lecturer);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Lecturer added successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid input. Please try again.";
            }

            return RedirectToAction("Dashboard");
        }

        // Method to add a new manager
        [HttpPost]
        public IActionResult AddManager(Manager manager)
        {
            if (ModelState.IsValid)
            {
                _context.Managers.Add(manager);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Manager added successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid input. Please try again.";
            }

            return RedirectToAction("Dashboard");
        }

        // Method to add a new coordinator
        [HttpPost]
        public IActionResult AddCoordinator(Coordinator coordinator)
        {
            if (ModelState.IsValid)
            {
                _context.Coordinators.Add(coordinator);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Coordinator added successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid input. Please try again.";
            }

            return RedirectToAction("Dashboard");
        }

        // Method to generate invoices for unpaid claims
        public IActionResult GenerateInvoices()
        {
            var unpaidClaims = _context.Approvals
                .Where(a => a.Status == "Not Paid")
                .Join(_context.Claims,
                    a => a.LecturerId,
                    c => c.LecturerId,
                    (a, c) => new { a.LecturerId, c.ClaimAmount })
                .GroupBy(x => x.LecturerId)
                .Select(group => new UnpaidClaimViewModel
                {
                    LecturerId = group.Key,
                    ClaimAmount = group.Sum(x => x.ClaimAmount)
                })
                .ToList();

            var paidInvoices = _context.Invoices.ToList();

            var viewModel = new GenerateInvoicesViewModel
            {
                UnpaidClaims = unpaidClaims,
                PaidInvoices = paidInvoices
            };

            return View(viewModel);
        }

        // Method to pay a lecturer for their unpaid claims
        [HttpPost]
        public IActionResult PayLecturer(int lecturerId)
        {
            var claimsToPay = _context.Approvals
                .Where(a => a.LecturerId == lecturerId && a.Status == "Not Paid")
                .ToList();

            if (claimsToPay.Any())
            {
                foreach (var claim in claimsToPay)
                {
                    claim.Status = "Paid";
                    _context.Approvals.Update(claim);
                }

                var totalClaimAmount = claimsToPay.Sum(c => _context.Claims.FirstOrDefault(cl => cl.ClaimId == c.ClaimId)?.ClaimAmount ?? 0);

                var lecturer = _context.Lecturers.FirstOrDefault(l => l.LecturerId == lecturerId);
                string lecturerName = lecturer != null ? lecturer.FirstName : "Unknown";

                var invoice = new Invoice
                {
                    LecturerId = lecturerId,
                    LecturerName = lecturerName,
                    TotalClaimAmount = totalClaimAmount,
                    Status = "Paid",
                    GeneratedDate = DateTime.Now,
                    PaymentDate = DateTime.Now
                };

                _context.Invoices.Add(invoice);
                _context.SaveChanges();
            }

            return RedirectToAction("GenerateInvoices");
        }

        // Method to view paid invoices
        public IActionResult ViewPaidInvoices()
        {
            var paidInvoices = _context.Invoices
                .Where(i => i.Status == "Paid")
                .ToList();

            return View(paidInvoices);
        }

        // Method to view all lecturers
        public IActionResult AllLecturers()
        {
            var lecturers = _context.Lecturers.ToList();
            return View(lecturers);
        }

        // Method to edit a lecturer
        public IActionResult EditLecturer(int id)
        {
            var lecturer = _context.Lecturers.FirstOrDefault(l => l.LecturerId == id);
            if (lecturer == null)
            {
                return NotFound();
            }
            return View(lecturer);
        }

        // Method to update a lecturer's information
        [HttpPost]
        public IActionResult EditLecturer(Lecturer updatedLecturer)
        {
            if (ModelState.IsValid)
            {
                var lecturer = _context.Lecturers.FirstOrDefault(l => l.LecturerId == updatedLecturer.LecturerId);
                if (lecturer != null)
                {
                    lecturer.FirstName = updatedLecturer.FirstName;
                    lecturer.Surname = updatedLecturer.Surname;
                    lecturer.Email = updatedLecturer.Email;
                    lecturer.HourlyRate = updatedLecturer.HourlyRate;

                    _context.Lecturers.Update(lecturer);
                    _context.SaveChanges();

                    return RedirectToAction("AllLecturers");
                }
            }
            return View(updatedLecturer);
        }
    }
}
