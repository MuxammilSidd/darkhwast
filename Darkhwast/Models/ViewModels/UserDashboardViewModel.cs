namespace Darkhwast.Models.ViewModels
{
    /// <summary>
    /// ViewModel for the user dashboard.
    /// </summary>
    public class UserDashboardViewModel
    {
        public int TotalComplaints { get; set; }
        public int PendingComplaints { get; set; }
        public int ResolvedComplaints { get; set; }
        public int InProgressComplaints { get; set; }
        public List<Complaint> RecentComplaints { get; set; } = new List<Complaint>();
    }
}
