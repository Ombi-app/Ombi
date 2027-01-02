using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Ombi.Helpers;

namespace Ombi.Api.IntegrationTests.Harness
{
    /// <summary>
    /// A deterministic authentication handler used by the integration tests. It authenticates
    /// every request as a fixed admin/power user, so we can exercise the [Authorize] endpoints
    /// the mobile app consumes without minting JWTs or going through the real login flow.
    /// </summary>
    public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string Scheme = "Test";
        /// <summary>Optional comma separated list of roles to use for the request instead of the defaults.</summary>
        public const string RolesHeader = "X-Test-Roles";
        public const string TestUserName = "testuser";
        public const string TestUserId = "test-user-id";

        public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Request.Headers.TryGetValue(RolesHeader, out var roles))
            {
                return Task.FromResult(AuthenticateResult.Success(CreateTicket(roles.ToString().Split(','))));
            }

            return Task.FromResult(AuthenticateResult.Success(CreateTicket(
                OmbiRoles.Admin, OmbiRoles.PowerUser, OmbiRoles.RequestMovie, OmbiRoles.RequestTv)));
        }

        private static AuthenticationTicket CreateTicket(params string[] roles)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, TestUserName),
                new Claim(ClaimTypes.NameIdentifier, TestUserId),
                new Claim("id", TestUserId),
            };
            claims.AddRange(roles.Select(x => new Claim(ClaimTypes.Role, x)));

            var identity = new ClaimsIdentity(claims, Scheme);
            return new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme);
        }
    }
}
