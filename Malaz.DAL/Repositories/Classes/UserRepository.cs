using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;


namespace Malaz.DAL.Repositories.Classes
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
        public User? GetByEmail(string email)
        {
            return context.Users
                .FirstOrDefault(u => u.Email == email);
        }

        public IEnumerable<User> GetUsersByRole(string role)
        {
            return context.Users
                .Where(u => u.Role == role)
                .ToList();
        }

        public IEnumerable<User> GetStaffByHospitalId(int hospitalId)
        {
            return context.Users
                .Where(u => u.HospitalId == hospitalId)
                .ToList();
        }
    }
}
