
using Achiever.Infrastructure.Database;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Achiever.Infrastructure.Endpoints.Filters
{
    public class AccountContextFilter<TRequest>(ILogger<AccountContextFilter<TRequest>> logger, UserManager<AppUser> userManager, IAccountContext accountContext) : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var user = await userManager.GetUserAsync(context.HttpContext.User);
            string currentTime = DateTime.Now.ToString("HH:mm:ss");

            if (user == null)
            {
                logger.LogWarning("[{Time}] {Request} rejected, no signed-in user", currentTime, typeof(TRequest).Name);
                return TypedResults.Unauthorized();
            }

            accountContext.AccountId = user.AccountId;
            logger.LogInformation("[{Time}] {Request} account context set to {Id}", currentTime, typeof(TRequest).Name, accountContext.AccountId);

            return await next(context);
        }
    }
}
