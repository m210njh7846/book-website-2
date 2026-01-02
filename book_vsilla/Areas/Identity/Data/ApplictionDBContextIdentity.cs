using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using whateLogin.domain.entites;

namespace book_vsilla.Areas.Identity.Data;

public class ApplictionDBContextIdentity : IdentityDbContext<IdentityUser>
{
    public ApplictionDBContextIdentity(DbContextOptions<ApplictionDBContextIdentity> options)
        : base(options)
    {
      
    }
    public DbSet<Villa> villas { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }
}
