namespace Darkhwast.Services
{
    /// <summary>
    /// Handles file upload operations: validation, unique naming, and storage.
    /// </summary>
    public class FileUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5 MB

        // Allowed file extensions
        private readonly string[] _allowedExtensions = {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp",
            ".pdf", ".doc", ".docx"
        };

        public FileUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        /// <summary>
        /// Validates the uploaded file (type and size).
        /// Returns an error message or null if valid.
        /// </summary>
        public string? Validate(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return "No file selected.";

            if (file.Length > _maxFileSize)
                return "File size exceeds the 5 MB limit.";

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                return $"File type '{extension}' is not allowed. Allowed: {string.Join(", ", _allowedExtensions)}";

            return null;
        }

        /// <summary>
        /// Saves the uploaded file to wwwroot/uploads with a unique filename.
        /// Returns the relative path and original filename.
        /// </summary>
        public async Task<(string RelativePath, string OriginalName)> SaveAsync(IFormFile file)
        {
            var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsDir))
                Directory.CreateDirectory(uploadsDir);

            // Generate unique filename to prevent conflicts
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var uniqueName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsDir, uniqueName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = $"/uploads/{uniqueName}";
            return (relativePath, file.FileName);
        }

        /// <summary>
        /// Deletes an uploaded file given its relative path.
        /// </summary>
        public void Delete(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;

            var fullPath = Path.Combine(_environment.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        /// <summary>
        /// Checks if the file is an image (for preview purposes).
        /// </summary>
        public static bool IsImage(string? path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif" || ext == ".bmp";
        }
    }
}
