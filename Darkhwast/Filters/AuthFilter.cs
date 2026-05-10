using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Darkhwast.Filters
{
    /// <summary>
    /// Action filter that checks if the user is authenticated via session.
    /// Redirects to login page if session has expired or user is not logged in.
    /// </summary>
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }
            base.OnActionExecuting(context);
        }
    }

    /// <summary>
    /// Action filter that restricts access based on user role.
    /// Must be used after AuthFilter.
    /// </summary>
    public class RoleFilter : ActionFilterAttribute
    {
        private readonly string _requiredRole;

        public RoleFilter(string requiredRole)
        {
            _requiredRole = requiredRole;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userRole = context.HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != _requiredRole)
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
