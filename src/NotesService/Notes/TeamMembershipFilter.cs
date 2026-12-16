using Microsoft.EntityFrameworkCore;
using NotesService.Auth;
using NotesService.Data;

namespace NotesService.Notes;

/// <summary>
/// Lets the request through only if the caller is a member of the route's team. Non-members and
/// missing teams both get 404, so the API doesn't reveal which teams exist.
/// </summary>
public class TeamMembershipFilter(NotesDbContext db) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var httpContext = context.HttpContext;
        var teamId = Convert.ToInt32(httpContext.GetRouteValue("teamId"));
        var userId = httpContext.User.GetUserId();

        var isMember = await db.TeamMembers.AnyAsync(m => m.TeamId == teamId && m.UserId == userId);

        return isMember ? await next(context) : TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
    }
}
