using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Darkhwast.Models.ViewModels
{
    /// <summary>
    /// ViewModel for creating a new complaint.
    /// </summary>
    public class CreateComplaintViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Priority is required.")]
        public string Priority { get; set; } = "Medium";

        [Display(Name = "Attachment")]
        public IFormFile? Attachment { get; set; }

        // For populating dropdowns
        public List<Category> Categories { get; set; } = new List<Category>();
    }

    /// <summary>
    /// ViewModel for editing an existing complaint.
    /// </summary>
    public class EditComplaintViewModel
    {
        public int ComplaintId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Priority is required.")]
        public string Priority { get; set; } = "Medium";

        [Display(Name = "Attachment")]
        public IFormFile? Attachment { get; set; }

        public string? ExistingAttachmentPath { get; set; }
        public string? ExistingAttachmentName { get; set; }

        // For populating dropdowns
        public List<Category> Categories { get; set; } = new List<Category>();
    }
}
