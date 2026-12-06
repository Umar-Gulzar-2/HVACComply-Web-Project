using System.Security.Claims;
using HvacComply.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HvacComply.Web.Data;

public class ApplicationUserClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> optionsAccessor)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, optionsAccessor)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim("company_id", user.CompanyId ?? ""));
        identity.AddClaim(new Claim("full_name", user.FullName ?? user.Email ?? "User"));
        identity.AddClaim(new Claim("active", user.IsActive ? "true" : "false"));
        return identity;
    }
}
