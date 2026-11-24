using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;

namespace Malaz.DAL.Repositories.Classes
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(AppDbContext context) : base(context)
        {

        }
        public IEnumerable<Notification> GetNotificationsByUserId(int userId)
        {
            return context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.SentAt)
                .ToList();
        }

        public IEnumerable<Notification> GetUnreadNotificationsByUserId(int userId)
        {
            return context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.SentAt)
                .ToList();
        }
    }
}
