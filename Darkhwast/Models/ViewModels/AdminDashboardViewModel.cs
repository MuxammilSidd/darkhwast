namespace Darkhwast.Models.ViewModels
{
    /// <summary>
    /// ViewModel for the admin dashboard containing statistics and recent data.
    /// </summary>
    public class AdminDashboardViewModel
    {
        public int TotalComplaints { get; set; }
        public int PendingComplaints { get; set; }
        public int AssignedComplaints { get; set; }
        public int InProgressComplaints { get; set; }
        public int ResolvedComplaints { get; set; }
        public int RejectedComplaints { get; set; }
        public int TotalUsers { get; set; }
        public int UnassignedComplaints { get; set; }
        public List<Complaint> RecentComplaints { get; set; } = new List<Complaint>();
    }
}
