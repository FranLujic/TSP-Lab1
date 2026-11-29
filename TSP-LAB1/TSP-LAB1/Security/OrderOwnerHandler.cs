
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using TSP_LAB1.Models;

namespace TSP_LAB1.Security;

public sealed class OrderOwnerHandler : AuthorizationHandler<OrderOwnerRequirement, CustomerOrder>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, OrderOwnerRequirement requirement, CustomerOrder resource)
    {
        // Administrator ima pristup svim narudzbama.
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // Dohvat identiteta korisnika iz JWT-a.
        var sub = context.User.FindFirstValue("sub");

        if (!Guid.TryParse(sub, out var userId))
            return Task.CompletedTask;

        // Korisnik ima pristup samo vlastitim narudzbama.
        if (resource.CustomerId == userId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
