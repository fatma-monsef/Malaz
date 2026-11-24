using Malaz.DAL.Entities;
namespace Malaz.DAL.Repositories.Interfaces
{
    public interface ISosRequestRepository : IGenericRepository<SosRequest>
    {
        IEnumerable<SosRequest> GetRequestsByUserId(int userId);
        IEnumerable<SosRequest> GetRequestsByStatus(string status);
        IEnumerable<SosRequest> GetRecentRequests();
    }

}
