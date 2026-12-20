using TheBugTracker.Client;
using Microsoft.AspNetCore.Mvc;
using TheBugTracker.Client.Models;
using TheBugTracker.Client.Helpers;
using TheBugTracker.Client.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace TheBugTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController(INotificationDTOService notificationService) : ControllerBase
    {
        private UserInfo UserInfo => UserInfoHelper.GetUserInfo(User)!;

        /// <summary>
        /// Get All Notifications
        /// </summary>
        /// <remarks>
        /// Retrieves all notifications for the current user
        /// </remarks>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationDTO>>> GetAllNotifications()
        {
            IEnumerable<NotificationDTO> notifications = await notificationService.GetAllNotificationsAsync(UserInfo);
            
            return Ok(notifications);
        }

        /// <summary>
        /// Get Latest Notifications
        /// </summary>
        /// <param name="count">The maximum number of notifications to retrieve</param>
        /// <remarks>
        /// Retrieves a fixed number of the latest notifications for the user.
        /// 
        /// This endpoint will return the latest _unread_ notifications first, followed by the latest read notifications.
        /// </remarks>
        [HttpGet("latest")]
        public async Task<ActionResult<IEnumerable<NotificationDTO>>> GetLatestNotifications([FromQuery] int count = 2)
        {
            IEnumerable<NotificationDTO> notifications = await notificationService.GetLatestNotificationsAsync(count, UserInfo);
            
            return Ok(notifications);
        }

        /// <summary>
        /// Get Unread Count
        /// </summary>
        /// <remarks>
        /// Returns the total numberof unread notifications for the current user.
        /// </remarks>
        [HttpGet("unread/count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            int count = await notificationService.GetUnreadCountAsync(UserInfo);

            return Ok(count);
        }
    }
}
