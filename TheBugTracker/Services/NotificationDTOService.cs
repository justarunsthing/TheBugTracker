using TheBugTracker.Client;
using TheBugTracker.Client.Models;
using TheBugTracker.Client.Interfaces;

namespace TheBugTracker.Services
{
    public class NotificationDTOService : INotificationDTOService
    {
        public Task<IEnumerable<NotificationDTO>> GetAllNotificationsAsync(UserInfo userInfo)
        {
            throw new NotImplementedException();
        }
    }
}
