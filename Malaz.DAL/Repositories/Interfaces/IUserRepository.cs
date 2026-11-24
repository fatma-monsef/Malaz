using Malaz.DAL.Entities;
namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        User? GetByEmail(string email);
        IEnumerable<User> GetUsersByRole(string role);
        IEnumerable<User> GetStaffByHospitalId(int hospitalId);
    }
}
