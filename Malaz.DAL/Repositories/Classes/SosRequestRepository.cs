using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;

namespace Malaz.DAL.Repositories.Classes
{
    public class SosRequestRepository : GenericRepository<SosRequest>, ISosRequestRepository
    {
        public SosRequestRepository(AppDbContext context) : base(context)
        {

        }
        public IEnumerable<SosRequest> GetRequestsByUserId(int userId)
        {
            return context.SosRequests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        public IEnumerable<SosRequest> GetRequestsByStatus(string status)
        {
            return context.SosRequests
                .Where(r => r.Status == status)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        public IEnumerable<SosRequest> GetRecentRequests()
        {
            return context.SosRequests
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }
    }
}
