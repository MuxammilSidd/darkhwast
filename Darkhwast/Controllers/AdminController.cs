using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Darkhwast.Data;
using Darkhwast.Models;
using Darkhwast.Models.ViewModels;
using Darkhwast.Filters;
using Darkhwast.Services;

namespace Darkhwast.Controllers
{
    /// <summary>
    /// Admin controller: dashboard, complaint management, user management, reports.
    /// All actions require Admin role.
    /// </summary>
    [AuthFilter]
    [TypeFilter(typeof(RoleFilter), Arguments = new object[] { "Admin" })]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var complaints = await _context.Complaints.ToListAsync();

            var viewModel = new AdminDashboardViewModel
            {
                TotalComplaints = complaints.Count,
                PendingComplaints = complaints.Count(c => c.Status == "Pending"),
                AssignedComplaints = complaints.Count(c => c.Status == "Assigned"),
                InProgressComplaints = complaints.Count(c => c.Status == "In Progress"),
                ResolvedComplaints = complaints.Count(c => c.Status == "Resolved"),
                RejectedComplaints = complaints.Count(c => c.Status == "Rejected"),
                TotalUsers = await _context.Users.CountAsync(),
                UnassignedComplaints = complaints.Count(c => c.Status == "Pending"),
                RecentComplaints = await _context.Complaints
                    .Include(c => c.Category)
                    .Include(c => c.SubmittedByUser)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(10)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // GET: /Admin/Complaints
        public async Task<IActionResult> Complaints(string? status, string? category, string? priority, string? search)
        {
            var query = _context.Complaints
                .Include(c => c.Category)
                .Include(c => c.SubmittedByUser)
                .Include(c => c.Assignment)
                    .ThenInclude(a => a!.AssignedToUser)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(c => c.Category!.CategoryName == category);

            if (!string.IsNullOrEmpty(priority))
                query = query.Where(c => c.Priority == priority);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(c => c.Title.Contains(search) || c.Description.Contains(search));

            var complaints = await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            ViewBag.StatusFilter = status;
            ViewBag.CategoryFilter = category;
            ViewBag.PriorityFilter = priority;
            ViewBag.SearchFilter = search;
            ViewBag.Categories = await _context.Categories.ToListAsync();

            return View(complaints);
        }

        // GET: /Admin/ComplaintDetails/5
        public async Task<IActionResult> ComplaintDetails(int id)
        {
            var complaint = await _context.Complaints
                .Include(c => c.Category)
                .Include(c => c.SubmittedByUser)
                .Include(c => c.Assignment)
                    .ThenInclude(a => a!.AssignedToUser)
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
                return NotFound();

            return View(complaint);
        }

        // POST: /Admin/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int complaintId, string status)
        {
            var complaint = await _context.Complaints.FindAsync(complaintId);
            if (complaint == null)
                return NotFound();

            complaint.Status = status;
            complaint.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return RedirectToAction("Complaints");
        }

        // GET: /Admin/AssignComplaint/5
        public async Task<IActionResult> AssignComplaint(int id)
        {
            var complaint = await _context.Complaints
                .Include(c => c.SubmittedByUser)
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
                return NotFound();

            var viewModel = new AssignComplaintViewModel
            {
                ComplaintId = complaint.ComplaintId,
                ComplaintTitle = complaint.Title,
                SubmittedBy = complaint.SubmittedByUser?.FullName ?? "Unknown",
                AvailableUsers = await _context.Users
                    .Include(u => u.Role)
                    .Where(u => u.IsActive)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // POST: /Admin/AssignComplaint
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignComplaint(AssignComplaintViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableUsers = await _context.Users
                    .Include(u => u.Role)
                    .Where(u => u.IsActive)
                    .ToListAsync();
                return View(model);
            }

            var adminId = HttpContext.Session.GetInt32("UserId") ?? 0;

            // Remove existing assignment if any
            var existingAssignment = await _context.ComplaintAssignments
                .FirstOrDefaultAsync(ca => ca.ComplaintId == model.ComplaintId);

            if (existingAssignment != null)
            {
                _context.ComplaintAssignments.Remove(existingAssignment);
            }

            // Create new assignment
            var assignment = new ComplaintAssignment
            {
                ComplaintId = model.ComplaintId,
                AssignedToUserId = model.AssignedToUserId,
                AssignedByAdminId = adminId,
                Notes = model.Notes,
                AssignedAt = DateTime.Now
            };

            _context.ComplaintAssignments.Add(assignment);

            // Update complaint status
            var complaint = await _context.Complaints.FindAsync(model.ComplaintId);
            if (complaint != null)
            {
                complaint.Status = "Assigned";
                complaint.UpdatedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Complaints");
        }

        // GET: /Admin/ManageUsers
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            return View(users);
        }

        // GET: /Admin/CreateUser
        public async Task<IActionResult> CreateUser()
        {
            var viewModel = new CreateUserViewModel
            {
                Roles = await _context.Roles.ToListAsync()
            };
            return View(viewModel);
        }

        // POST: /Admin/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Roles = await _context.Roles.ToListAsync();
                return View(model);
            }

            // Check for duplicate email
            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "A user with this email already exists.");
                model.Roles = await _context.Roles.ToListAsync();
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = PasswordHasher.Hash(model.Password),
                RoleId = model.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageUsers");
        }

        // GET: /Admin/EditUser/5
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            var viewModel = new EditUserViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                RoleId = user.RoleId,
                IsActive = user.IsActive,
                Roles = await _context.Roles.ToListAsync()
            };

            return View(viewModel);
        }

        // POST: /Admin/EditUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Roles = await _context.Roles.ToListAsync();
                return View(model);
            }

            var user = await _context.Users.FindAsync(model.UserId);
            if (user == null)
                return NotFound();

            // Check for duplicate email (exclude current user)
            if (await _context.Users.AnyAsync(u => u.Email == model.Email && u.UserId != model.UserId))
            {
                ModelState.AddModelError("Email", "A user with this email already exists.");
                model.Roles = await _context.Roles.ToListAsync();
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.RoleId = model.RoleId;
            user.IsActive = model.IsActive;

            // Only update password if provided
            if (!string.IsNullOrEmpty(model.Password))
            {
                user.PasswordHash = PasswordHasher.Hash(model.Password);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("ManageUsers");
        }

        // POST: /Admin/ToggleUserStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageUsers");
        }

        // GET: /Admin/Reports
        public async Task<IActionResult> Reports()
        {
            var complaints = await _context.Complaints
                .Include(c => c.Category)
                .ToListAsync();

            // Stats by category
            ViewBag.CategoryStats = complaints
                .GroupBy(c => c.Category?.CategoryName ?? "Unknown")
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            // Stats by status
            ViewBag.StatusStats = complaints
                .GroupBy(c => c.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            // Stats by priority
            ViewBag.PriorityStats = complaints
                .GroupBy(c => c.Priority)
                .Select(g => new { Priority = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            // Monthly trend (last 6 months)
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);
            ViewBag.MonthlyStats = complaints
                .Where(c => c.CreatedAt >= sixMonthsAgo)
                .GroupBy(c => c.CreatedAt.ToString("MMM yyyy"))
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToList();

            ViewBag.TotalComplaints = complaints.Count;
            ViewBag.ResolvedPercentage = complaints.Count > 0
                ? Math.Round((double)complaints.Count(c => c.Status == "Resolved") / complaints.Count * 100, 1)
                : 0;

            return View();
        }
    }
}
