using TheBugTracker.Client;
using TheBugTracker.Models;
using TheBugTracker.Interfaces;

namespace TheBugTracker.Repository
{
    public class NotificationRepository : INotificationRepository
    {
        public Task<IEnumerable<Notification>> GetAllNotificationsAsync(UserInfo userInfo)
        {
            throw new NotImplementedException();
        }
    }
}
