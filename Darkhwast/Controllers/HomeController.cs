using Microsoft.AspNetCore.Mvc;

namespace Darkhwast.Controllers
{
    /// <summary>
    /// Home controller: redirects to login or appropriate dashboard.
    /// </summary>
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // If user is logged in, redirect to dashboard
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                var role = HttpContext.Session.GetString("UserRole");
                if (role == "Admin")
                    return RedirectToAction("Dashboard", "Admin");
                return RedirectToAction("Dashboard", "UserDashboard");
            }

            return RedirectToAction("Login", "Account");
        }
    }
}
