using System.ComponentModel.DataAnnotations;

namespace Darkhwast.Models
{
    /// <summary>
    /// Represents a user role in the system (Admin or User).
    /// </summary>
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [StringLength(50)]
        public string RoleName { get; set; } = string.Empty;

        // Navigation property
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
