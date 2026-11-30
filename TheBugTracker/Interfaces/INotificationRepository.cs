using TheBugTracker.Client;
using TheBugTracker.Models;

namespace TheBugTracker.Interfaces
{
    public interface INotificationRepository
    {
        /// <param name="userInfo">The claims of the current user</param>
        /// <returns>All of a user's notifications</returns>
        Task<IEnumerable<Notification>> GetAllNotificationsAsync(UserInfo userInfo);
    }
}
