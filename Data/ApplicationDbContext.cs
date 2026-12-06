using HvacComply.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HvacComply.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FullName).HasMaxLength(160);
            entity.Property(x => x.CompanyId).HasMaxLength(64);
            entity.Property(x => x.EpaCertType).HasMaxLength(40);
            entity.Property(x => x.EpaCertNumber).HasMaxLength(80);
            entity.Property(x => x.EpaCertOrg).HasMaxLength(160);
        });
    }
}
