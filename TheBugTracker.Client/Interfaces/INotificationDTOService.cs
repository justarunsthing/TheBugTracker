using TheBugTracker.Client.Enums;
using TheBugTracker.Client.Models;

namespace TheBugTracker.Client.Interfaces
{
    public interface INotificationDTOService
    {
        /// <param name="userInfo">The claims of the current user</param>
        /// <returns>All of a user's notifications</returns>
        Task<IEnumerable<NotificationDTO>> GetAllNotificationsAsync(UserInfo userInfo);

        /// <summary>
        /// Get a limited number of the latest notifications for a user
        /// </summary>
        /// <param name="count">The maximum number of notifications to retrieve</param>
        /// <param name="userInfo">The claims of the current user</param>
        Task<IEnumerable<NotificationDTO>> GetLatestNotificationsAsync(int count, UserInfo userInfo);

        /// <param name="userInfo">The claims of the current user</param>
        /// <returns>The number of unread notifications for the user</returns>
        Task<int> GetUnreadCountAsync(UserInfo userInfo);

        /// <summary>
        /// Marks a specific notification as viewed
        /// </summary>
        /// <param name="notificationId">The Id of the notification</param>
        /// <param name="userInfo">The claims of the current user</param>
        Task MarkNotificationAsReadAsync(int notificationId, UserInfo userInfo);

        /// <summary>
        /// Marks all notifications as read if <paramref name="type"/> is not null, 
        /// marks all notifications with that type as read.
        /// </summary>
        /// <param name="userInfo">The claims of the current user</param>
        /// <param name="type">Optional, the type of notifications to mark as read</param>
        Task MarkAllNotificationsAsReadAsync(UserInfo userInfo, NotificationType? type = null);
    }
}
