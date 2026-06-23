using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LinkUpPro.Infrastructure.Identity.Service
{
    public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser>
    {
        public CustomUserClaimsPrincipalFactory(
            UserManager<AppUser> userManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, optionsAccessor)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            identity.AddClaim(new Claim(ClaimTypes.GivenName, user.Nombre ?? ""));
            identity.AddClaim(new Claim("Apellidos", user.Apellidos ?? ""));
            identity.AddClaim(new Claim("FotoPerfilURL", user.FotoPerfilURL ?? ""));
            
            return identity;
        }
    }
}
