using HekkiCloud.Application.Access;
using HekkiCloud.Infrastructure.Access;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace HekkiCloud.Api.Access
{
    public class ApiKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IApiKeyLookup lookup,
        AccessContext access) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string SchemeName = "ApiKey";
        private const string BearerPrefix = "Bearer ";

        protected async override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var header = Request.Headers.Authorization.ToString();

            if (!header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return AuthenticateResult.NoResult();
            }
            var hash = ApiKeySecret.Hash(header[BearerPrefix.Length..]);
            var foundApiKey = await lookup.FindByHashAsync(hash, Context.RequestAborted);
            if (foundApiKey is null)
            {
                return AuthenticateResult.Fail("Invalid API key");
            }

            access.UseClub(foundApiKey.ClubId);

            var claims = new List<Claim>
            {
                new("key_id", foundApiKey.KeyId.ToString()),
                new("club_id", foundApiKey.ClubId.ToString()),
            };
            foreach (var scope in foundApiKey.Scopes)
                claims.Add(new Claim("scope", scope));

            var identity = new ClaimsIdentity(claims, SchemeName);
            var principal = new ClaimsPrincipal(identity);
            return AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName));
        }
    }
}
