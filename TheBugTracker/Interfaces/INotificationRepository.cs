using TheBugTracker.Client;
using TheBugTracker.Models;

namespace TheBugTracker.Interfaces
{
    public interface INotificationRepository
    {
        /// <param name="userInfo">The claims of the current user</param>
        /// <returns>All of a user's notifications</returns>
        Task<IEnumerable<Notification>> GetAllNotificationsAsync(UserInfo userInfo);

        /// <summary>
        /// Get a limited number of the latest notifications for a user
        /// </summary>
        /// <param name="count">The maximum number of notifications to retrieve</param>
        /// <param name="userInfo">The claims of the current user</param>
        Task<IEnumerable<Notification>> GetLatestNotificationsAsync(int count, UserInfo userInfo);

        /// <param name="userInfo">The claims of the current user</param>
        /// <returns>The number of unread notifications for the user</returns>
        Task<int> GetUnreadCountAsync(UserInfo userInfo);

        /// <summary>
        /// Marks a specific notification as viewed
        /// </summary>
        /// <param name="notificationId">The Id of the notification</param>
        /// <param name="userInfo">The claims of the current user</param>
        Task MarkNotificationAsReadAsync(int notificationId, UserInfo userInfo);
    }
}
