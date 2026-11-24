using Malaz.DAL.Entities;
namespace Malaz.DAL.Repositories.Interfaces
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        IEnumerable<Notification> GetNotificationsByUserId(int userId);
        IEnumerable<Notification> GetUnreadNotificationsByUserId(int userId);
    }
}
