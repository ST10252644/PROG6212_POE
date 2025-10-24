using LecturerClaims.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LecturerClaims.Services
{
    public class ClaimService
    {
        
        private readonly LecturerClaimsDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ClaimService> _logger;

        // Constructor
        public ClaimService(LecturerClaimsDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<ClaimService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // Create a new claim asynchronously
        public async Task<bool> CreateClaimAsync(Claim claim)
        {
            try
            {
                // Validate the claim data here
                if (claim == null || claim.LecturerId <= 0 || claim.HoursWorked <= 0)
                {
                    throw new ArgumentException("Invalid claim data");
                }

                claim.Status = "Pending";  
                claim.SubmittedDate = DateTime.Now;  

                await _context.Claims.AddAsync(claim);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while saving claim to the database.");
                return false;
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid claim data.");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while creating claim.");
                return false;
            }
        }

        // Retrieve lecturer by ID
        public async Task<Lecturer?> GetLecturerByIdAsync(int lecturerId)
        {
            return await _context.Lecturers
                .FirstOrDefaultAsync(l => l.LecturerId == lecturerId);
        }

        // Create a new lecturer asynchronously
        public async Task<bool> CreateLecturerAsync(Lecturer lecturer)
        {
            try
            {
                if (lecturer == null)
                {
                    throw new ArgumentNullException(nameof(lecturer), "Lecturer cannot be null");
                }

                await _context.Lecturers.AddAsync(lecturer);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while saving lecturer to the database.");
                return false;
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogError(ex, "Invalid lecturer data.");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while creating lecturer.");
                return false;
            }
        }

        // Get all claims asynchronously
        public async Task<List<Claim>> GetAllClaimsAsync()
        {
            try
            {
                return await _context.Claims.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving claims.");
                return new List<Claim>();
            }
        }

        // Get a claim by its ID asynchronously
        public async Task<Claim?> GetClaimByIdAsync(int id)
        {
            try
            {
                return await _context.Claims.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving claim by ID.");
                return null;
            }
        }

        // Update a claim asynchronously
        public async Task UpdateClaimAsync(Claim claim)
        {
            try
            {
                if (claim == null)
                {
                    throw new ArgumentNullException(nameof(claim), "Claim cannot be null");
                }

                _context.Claims.Update(claim);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while updating claim.");
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogError(ex, "Invalid claim data.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while updating claim.");
            }
        }

        // Add manager asynchronously
        public async Task AddManagerAsync(Manager manager)
        {
            try
            {
                _context.Managers.Add(manager);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while adding manager.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while adding manager.");
            }
        }

        // Add coordinator asynchronously
        public async Task AddCoordinatorAsync(Coordinator coordinator)
        {
            try
            {
                _context.Coordinators.Add(coordinator);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while adding coordinator.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while adding coordinator.");
            }
        }

        // Add approval asynchronously
        public async Task AddApprovalAsync(Approval approval)
        {
            try
            {
                await _context.Approvals.AddAsync(approval);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while adding approval.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while adding approval.");
            }
        }

        // Get the current coordinator asynchronously
        public async Task<Coordinator?> GetCurrentCoordinatorAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null || httpContext.User == null)
            {
                return null;
            }

            var emailClaim = httpContext.User.Claims.FirstOrDefault(c => c.Type == "email")?.Value;

            if (string.IsNullOrEmpty(emailClaim))
            {
                return null;
            }

            return await _context.Coordinators.FirstOrDefaultAsync(c => c.Email == emailClaim);
        }

        // Get all coordinators asynchronously
        public async Task<List<Coordinator>> GetAllCoordinatorsAsync()
        {
            return await _context.Coordinators.ToListAsync();
        }

        // Get all managers asynchronously
        public async Task<List<Manager>> GetAllManagersAsync()
        {
            return await _context.Managers.ToListAsync();
        }

        // Get all approvals asynchronously
        public async Task<List<Approval>> GetAllApprovalsAsync()
        {
            return await _context.Approvals.ToListAsync();
        }

        //automation for claim validation
        public bool ValidateClaim(Claim claim)
        {
            
            if (claim.HoursWorked < 1)
            {
                return false; 
            }
            if (claim.HoursWorked > 50)
            {
                return false; 
            }
            if (claim.HourlyRate <= 0)
            {
                return false; 
            }

            return true; 
        }

    }
}
