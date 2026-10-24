using Achiever.Infrastructure.Database;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Achiever.Tests.Integration
{
    public class AchieverApiFactory : WebApplicationFactory<Program>
    {
        private const string Password = "Test123!";
        private readonly string _databaseName = Guid.NewGuid().ToString();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_databaseName));
            });
        }

        // The auth cookie is Secure, so the client has to talk https for the cookie to be sent back.
        public HttpClient CreateAnonymousClient() =>
            CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

        public async Task<HttpClient> CreateSignedInClientAsync(string? email = null)
        {
            email ??= $"{Guid.NewGuid()}@test";

            using (var scope = Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
                var result = await userManager.CreateAsync(new AppUser { UserName = email, Email = email }, Password);
                result.Succeeded.Should().BeTrue();
            }

            var client = CreateAnonymousClient();
            var response = await client.PostAsJsonAsync("login?useCookies=true", new { email, password = Password });
            response.EnsureSuccessStatusCode();
            return client;
        }

        public async Task DeleteUserAsync(string email)
        {
            using var scope = Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = await userManager.FindByEmailAsync(email);
            var result = await userManager.DeleteAsync(user!);
            result.Succeeded.Should().BeTrue();
        }
    }
}
