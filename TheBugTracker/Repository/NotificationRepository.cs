using TheBugTracker.Data;
using TheBugTracker.Client;
using TheBugTracker.Models;
using TheBugTracker.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TheBugTracker.Repository
{
    public class NotificationRepository(IDbContextFactory<ApplicationDbContext> contextFactory) : INotificationRepository
    {
        public async Task<IEnumerable<Notification>> GetAllNotificationsAsync(UserInfo userInfo)
        {
            await using ApplicationDbContext context = contextFactory.CreateDbContext();

            List<Notification> notifications = await context.Notifications
                .Where(n => n.RecipientId == userInfo.UserId)
                .ToListAsync();

            return notifications;
        }
    }
}
