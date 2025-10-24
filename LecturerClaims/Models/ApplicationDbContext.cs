using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LecturerClaims.Models
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {

            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }

            // Add DbSet properties for application entities
            public DbSet<ApplicationUser> AllUsers { get; set; }
            public DbSet<Lecturer> Lecturers { get; set; }
            public DbSet<Manager> Managers { get; set; }
            public DbSet<Coordinator> Coordinators { get; set; }
            public DbSet<HR> hRs { get; set; }

        // This method is called when the model for a context is created
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("AllUsers"); 
            });
        }
    }
}
