using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Darkhwast.Data;
using Darkhwast.Models.ViewModels;
using Darkhwast.Filters;

namespace Darkhwast.Controllers
{
    /// <summary>
    /// User dashboard controller: displays user-specific statistics and recent complaints.
    /// </summary>
    [AuthFilter]
    public class UserDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /UserDashboard/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var complaints = await _context.Complaints
                .Include(c => c.Category)
                .Where(c => c.SubmittedByUserId == userId)
                .ToListAsync();

            var viewModel = new UserDashboardViewModel
            {
                TotalComplaints = complaints.Count,
                PendingComplaints = complaints.Count(c => c.Status == "Pending"),
                ResolvedComplaints = complaints.Count(c => c.Status == "Resolved"),
                InProgressComplaints = complaints.Count(c => c.Status == "In Progress" || c.Status == "Assigned"),
                RecentComplaints = complaints
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(5)
                    .ToList()
            };

            return View(viewModel);
        }
    }
}
