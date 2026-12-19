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
        /// Gets Latest Notifications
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
    }
}
