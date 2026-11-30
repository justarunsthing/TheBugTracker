using TheBugTracker.Client.Models;

namespace TheBugTracker.Client.Interfaces
{
    public interface INotificationDTOService
    {
        /// <param name="userInfo">The claims of the current user</param>
        /// <returns>All of a user's notifications</returns>
        Task<IEnumerable<NotificationDTO>> GetAllNotificationsAsync(UserInfo userInfo);
    }
}
