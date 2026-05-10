using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Darkhwast.Models
{
    /// <summary>
    /// Represents a complaint submitted by a user.
    /// </summary>
    public class Complaint
    {
        [Key]
        public int ComplaintId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Required(ErrorMessage = "Priority is required.")]
        [StringLength(20)]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Assigned, In Progress, Resolved, Rejected

        [StringLength(500)]
        public string? AttachmentPath { get; set; }

        [StringLength(100)]
        public string? AttachmentOriginalName { get; set; }

        [Required]
        public int SubmittedByUserId { get; set; }

        [ForeignKey("SubmittedByUserId")]
        public User? SubmittedByUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ComplaintAssignment? Assignment { get; set; }
    }
}
