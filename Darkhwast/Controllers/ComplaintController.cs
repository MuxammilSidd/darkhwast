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
    /// Complaint controller: handles complaint CRUD for regular users.
    /// </summary>
    [AuthFilter]
    public class ComplaintController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly FileUploadService _fileUploadService;

        public ComplaintController(ApplicationDbContext context, FileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        // GET: /Complaint/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new CreateComplaintViewModel
            {
                Categories = await _context.Categories.ToListAsync()
            };
            return View(viewModel);
        }

        // POST: /Complaint/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateComplaintViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _context.Categories.ToListAsync();
                return View(model);
            }

            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var complaint = new Complaint
            {
                Title = model.Title,
                Description = model.Description,
                CategoryId = model.CategoryId,
                Priority = model.Priority,
                Status = "Pending",
                SubmittedByUserId = userId,
                CreatedAt = DateTime.Now
            };

            // Handle file upload
            if (model.Attachment != null)
            {
                var validationError = _fileUploadService.Validate(model.Attachment);
                if (validationError != null)
                {
                    ModelState.AddModelError("Attachment", validationError);
                    model.Categories = await _context.Categories.ToListAsync();
                    return View(model);
                }

                var (relativePath, originalName) = await _fileUploadService.SaveAsync(model.Attachment);
                complaint.AttachmentPath = relativePath;
                complaint.AttachmentOriginalName = originalName;
            }

            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyComplaints");
        }

        // GET: /Complaint/MyComplaints
        public async Task<IActionResult> MyComplaints()
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var complaints = await _context.Complaints
                .Include(c => c.Category)
                .Include(c => c.Assignment)
                    .ThenInclude(a => a!.AssignedToUser)
                .Where(c => c.SubmittedByUserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(complaints);
        }

        // GET: /Complaint/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var userRole = HttpContext.Session.GetString("UserRole");

            var complaint = await _context.Complaints
                .Include(c => c.Category)
                .Include(c => c.SubmittedByUser)
                .Include(c => c.Assignment)
                    .ThenInclude(a => a!.AssignedToUser)
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
                return NotFound();

            // Users can only view their own complaints
            if (userRole != "Admin" && complaint.SubmittedByUserId != userId)
                return RedirectToAction("AccessDenied", "Account");

            return View(complaint);
        }

        // GET: /Complaint/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c => c.ComplaintId == id && c.SubmittedByUserId == userId);

            if (complaint == null)
                return NotFound();

            // Only allow editing if complaint is still Pending (not yet assigned)
            if (complaint.Status != "Pending")
            {
                TempData["Error"] = "You can only edit complaints that are in Pending status.";
                return RedirectToAction("MyComplaints");
            }

            var viewModel = new EditComplaintViewModel
            {
                ComplaintId = complaint.ComplaintId,
                Title = complaint.Title,
                Description = complaint.Description,
                CategoryId = complaint.CategoryId,
                Priority = complaint.Priority,
                ExistingAttachmentPath = complaint.AttachmentPath,
                ExistingAttachmentName = complaint.AttachmentOriginalName,
                Categories = await _context.Categories.ToListAsync()
            };

            return View(viewModel);
        }

        // POST: /Complaint/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditComplaintViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _context.Categories.ToListAsync();
                return View(model);
            }

            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c => c.ComplaintId == model.ComplaintId && c.SubmittedByUserId == userId);

            if (complaint == null)
                return NotFound();

            if (complaint.Status != "Pending")
            {
                TempData["Error"] = "You can only edit complaints that are in Pending status.";
                return RedirectToAction("MyComplaints");
            }

            complaint.Title = model.Title;
            complaint.Description = model.Description;
            complaint.CategoryId = model.CategoryId;
            complaint.Priority = model.Priority;
            complaint.UpdatedAt = DateTime.Now;

            // Handle new file upload
            if (model.Attachment != null)
            {
                var validationError = _fileUploadService.Validate(model.Attachment);
                if (validationError != null)
                {
                    ModelState.AddModelError("Attachment", validationError);
                    model.Categories = await _context.Categories.ToListAsync();
                    return View(model);
                }

                // Delete old file if exists
                if (!string.IsNullOrEmpty(complaint.AttachmentPath))
                {
                    _fileUploadService.Delete(complaint.AttachmentPath);
                }

                var (relativePath, originalName) = await _fileUploadService.SaveAsync(model.Attachment);
                complaint.AttachmentPath = relativePath;
                complaint.AttachmentOriginalName = originalName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("MyComplaints");
        }

        // GET: /Complaint/Track/5
        public async Task<IActionResult> Track(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var userRole = HttpContext.Session.GetString("UserRole");

            var complaint = await _context.Complaints
                .Include(c => c.Category)
                .Include(c => c.SubmittedByUser)
                .Include(c => c.Assignment)
                    .ThenInclude(a => a!.AssignedToUser)
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
                return NotFound();

            // Users can only track their own complaints
            if (userRole != "Admin" && complaint.SubmittedByUserId != userId)
                return RedirectToAction("AccessDenied", "Account");

            return View(complaint);
        }

        // GET: /Complaint/Download/5
        public async Task<IActionResult> Download(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var userRole = HttpContext.Session.GetString("UserRole");

            var complaint = await _context.Complaints.FindAsync(id);
            if (complaint == null || string.IsNullOrEmpty(complaint.AttachmentPath))
                return NotFound();

            // Access check
            if (userRole != "Admin" && complaint.SubmittedByUserId != userId)
                return RedirectToAction("AccessDenied", "Account");

            var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var filePath = Path.Combine(webRootPath, complaint.AttachmentPath.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = GetContentType(filePath);
            var fileName = complaint.AttachmentOriginalName ?? Path.GetFileName(filePath);

            return PhysicalFile(filePath, contentType, fileName);
        }

        private static string GetContentType(string path)
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return ext switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };
        }
    }
}
