using System.ComponentModel.DataAnnotations;

namespace Darkhwast.Models.ViewModels
{
    /// <summary>
    /// ViewModel for assigning a complaint to a user.
    /// </summary>
    public class AssignComplaintViewModel
    {
        public int ComplaintId { get; set; }
        public string ComplaintTitle { get; set; } = string.Empty;
        public string SubmittedBy { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a user to assign.")]
        [Display(Name = "Assign To")]
        public int AssignedToUserId { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // For dropdown
        public List<User> AvailableUsers { get; set; } = new List<User>();
    }
}
