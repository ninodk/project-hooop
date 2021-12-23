using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Hooop.Client.Shared
{
    public class FakeAuthenticationProvider : AuthenticationStateProvider
    {
        public static ClaimsPrincipal Anonymous => new(new ClaimsIdentity());

        public static ClaimsPrincipal Administrator =>
            new(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "Fake Administrator"),
                new Claim(ClaimTypes.Email, "fake-administrator@gmail.com"),
                new Claim(ClaimTypes.Role, "Administrator"),
            }, "Fake Authentication"));

        public static ClaimsPrincipal Buyer =>
            new(new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.Name, "Fake Buyer"),
            new Claim(ClaimTypes.Email, "fake-buyer@gmail.com"),
            new Claim(ClaimTypes.Role, "Buyer"),
             }, "Fake Authentication"));

        public static ClaimsPrincipal Artist =>
            new(new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.Name, "Fake Artist"),
            new Claim(ClaimTypes.Email, "fake-artist@gmail.com"),
            new Claim(ClaimTypes.Role, "Artist"),
             }, "Fake Authentication"));

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            return Task.FromResult(new AuthenticationState(Administrator));
        }
    }
}
