using TheBugTracker.Client.Enums;
using TheBugTracker.Client.Models;
using TheBugTracker.Client.Interfaces;

namespace TheBugTracker.Client.Services
{
    public class WASMNotificationDTOService(HttpClient http) : INotificationDTOService
    {
        public Task<IEnumerable<NotificationDTO>> GetAllNotificationsAsync(UserInfo userInfo)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<NotificationDTO>> GetLatestNotificationsAsync(int count, UserInfo userInfo)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetUnreadCountAsync(UserInfo userInfo)
        {
            throw new NotImplementedException();
        }

        public Task MarkAllNotificationsAsReadAsync(UserInfo userInfo, NotificationType? type = null)
        {
            throw new NotImplementedException();
        }

        public Task MarkNotificationAsReadAsync(int notificationId, UserInfo userInfo)
        {
            throw new NotImplementedException();
        }
    }
}
