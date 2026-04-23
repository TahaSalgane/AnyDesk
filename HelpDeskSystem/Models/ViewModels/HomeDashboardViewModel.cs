using HelpDeskSystem.Data.Entities;

namespace HelpDeskSystem.Models.ViewModels
{
    public class HomeDashboardViewModel
    {
        public string UserRole { get; set; } = string.Empty;
        public int TotalTickets { get; set; }
        public int NewTickets { get; set; }
        public int OpenTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public IEnumerable<Ticket> RecentTickets { get; set; } = new List<Ticket>();
    }
}
