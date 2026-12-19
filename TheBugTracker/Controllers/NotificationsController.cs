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

        [HttpGet("latest")]
        public async Task<ActionResult<IEnumerable<NotificationDTO>>> GetLatestNotifications([FromQuery] int count = 2)
        {
            IEnumerable<NotificationDTO> notifications = await notificationService.GetLatestNotificationsAsync(count, UserInfo);
            
            return Ok(notifications);
        }
    }
}
