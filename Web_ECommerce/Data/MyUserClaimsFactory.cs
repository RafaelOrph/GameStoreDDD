using Entities.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Web_ECommerce.Data
{
    public class MyUserClaimsFactory : UserClaimsPrincipalFactory<ApplicationUser>
    {
        public MyUserClaimsFactory(
            UserManager<ApplicationUser> userManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, optionsAccessor)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("NomeUsuario", user.Nome ?? ""));
            identity.AddClaim(new Claim(ClaimTypes.Role, user.Tipo.ToString()));

            return identity;
        }
    }
}