using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;



namespace Malaz.DAL.Repositories.Classes
{
    public class BedRepository : GenericRepository<Bed>, IBedRepository
    {
   
        public BedRepository(AppDbContext context) : base(context)
        {
        }
        public IEnumerable<Bed> GetAvailableBedsByDepartment(int departmentId)
        {
            return context.Beds
                .Where(b => b.DepartmentId == departmentId && b.Status == "Available")
                .ToList();
        }

        public IEnumerable<Bed> GetBedsByStatus(string status)
        {
            return context.Beds
                .Where(b => b.Status == status)
                .ToList();
        }

    }
}
