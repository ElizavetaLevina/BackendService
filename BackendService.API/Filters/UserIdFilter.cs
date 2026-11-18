using Microsoft.AspNetCore.Mvc.Filters;
using Shared.Contracts.Exceptions;
using System.Security.Claims;

namespace BackendService.API.Filters
{
	public class UserIdFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userIdClaim = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out var userId)) throw new ForbiddenException("User ID не найден в claims");

            context.HttpContext.Items["UserId"] = userId;
        }
    }
}
