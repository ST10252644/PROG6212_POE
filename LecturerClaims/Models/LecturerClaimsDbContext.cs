using Microsoft.EntityFrameworkCore;
using LecturerClaims.Models;
using LecturerClaims.Services;


namespace LecturerClaims.Models
{
    
    public class LecturerClaimsDbContext : DbContext
    {
        // Add DbSet properties for your entities
        public LecturerClaimsDbContext(DbContextOptions<LecturerClaimsDbContext> options)
            : base(options)
        {
        }

        // Add DbSet properties for your entities
        public DbSet<Claim>? Claims { get; set; }
        public DbSet<Manager>? Managers { get; set; }
        public DbSet<Coordinator>? Coordinators { get; set; }
        public DbSet<Approval>? Approvals { get; set; }
        public DbSet<Lecturer>? Lecturers { get; set; }
        public DbSet<Invoice>? Invoices { get; set; }


    }

}
