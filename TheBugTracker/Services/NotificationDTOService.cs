using TheBugTracker.Client;
using TheBugTracker.Models;
using TheBugTracker.Interfaces;
using TheBugTracker.Client.Models;
using TheBugTracker.Client.Interfaces;

namespace TheBugTracker.Services
{
    public class NotificationDTOService(INotificationRepository repository) : INotificationDTOService
    {
        public async Task<IEnumerable<NotificationDTO>> GetAllNotificationsAsync(UserInfo userInfo)
        {
            IEnumerable<Notification> notifications = await repository.GetAllNotificationsAsync(userInfo);
            IEnumerable<NotificationDTO> dtos = notifications.Select(n => n.ToDTO());

            return dtos;
        }

        public Task<IEnumerable<NotificationDTO>> GetLatestNotificationsAsync(int count, UserInfo userInfo)
        {
            throw new NotImplementedException();
        }

        public async Task<int> GetUnreadCountAsync(UserInfo userInfo)
        {
            int count = await repository.GetUnreadCountAsync(userInfo);

            return count;
        }
    }
}
