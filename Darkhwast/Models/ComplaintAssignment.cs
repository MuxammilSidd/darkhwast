using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Darkhwast.Models
{
    /// <summary>
    /// Represents the assignment of a complaint to a staff member by an admin.
    /// </summary>
    public class ComplaintAssignment
    {
        [Key]
        public int AssignmentId { get; set; }

        [Required]
        public int ComplaintId { get; set; }

        [ForeignKey("ComplaintId")]
        public Complaint? Complaint { get; set; }

        [Required]
        public int AssignedToUserId { get; set; }

        [ForeignKey("AssignedToUserId")]
        public User? AssignedToUser { get; set; }

        public int AssignedByAdminId { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.Now;
    }
}
