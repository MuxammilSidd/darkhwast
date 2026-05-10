using System.ComponentModel.DataAnnotations;

namespace Darkhwast.Models
{
    /// <summary>
    /// Represents a complaint category (Technical, Maintenance, HR, Academic, Other).
    /// </summary>
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }
}
