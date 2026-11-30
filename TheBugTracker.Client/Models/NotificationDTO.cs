using System.ComponentModel;
using TheBugTracker.Client.Enums;
using System.ComponentModel.DataAnnotations;

namespace TheBugTracker.Client.Models
{
    public class NotificationDTO
    {
        private DateTimeOffset _created;

        [Description("The unique identifier for a notification")]
        public int Id { get; set; }

        [Description("The short title of a notification")]
        public required string Title { get; set; }

        [Description("The message content of a notification")]
        public required string Message { get; set; }

        [Description("The date and time the notification was created in UTC")]
        public DateTimeOffset Created
        {
            get => _created.ToLocalTime();
            set => _created = value.ToUniversalTime();
        }

        [Description("Indicates the relation of a notification")]
        public NotificationType Type { get; set; }

        [Description("True if he user has read/interacted with this notification")]
        public bool HasBeenViewed { get; set; }

        // Navigational Properties
        // Maybe related to a ticket or a project
        [Description("If Id of the ticket related to this notification if the Type is Ticket")]
        public int? TicketId { get; set; }

        [Description("The related ticket")]
        public TicketDTO? Ticket { get; set; }

        [Description("If Id of the project related to this notification, if the Type is Project")]
        public int? ProjectId { get; set; }

        [Description("The related project")]
        public ProjectDTO? Project { get; set; }

        [Description("The Id of the user whose action created this notification")]
        public required string SenderId { get; set; }

        [Description("The user whose action created a notification")]
        public UserDTO? Sender { get; set; }
    }
}
