using System.ComponentModel;

namespace TheBugTracker.Client.Models
{
    public class DashboardDTO
    {
        [Description("The total number of projects in the company")]
        public int TotalProjectCount { get; set; }

        [Description("The total number of tickets in the company")]
        public int TotalTicketCount { get; set; }

        [Description("The total number of tickets not in a resolved status")]
        public int OpenTicketCount { get; set; }

        [Description("The total number of tickets in a resolved status")]
        public int ResolvedTicketCount { get; set; }

        [Description("The five most recently updated tickets in the company")]
        public IEnumerable<TicketDTO> RecentlyUpdatedTickets { get; set; } = [];

    }
}
