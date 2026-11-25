using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;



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

        public IEnumerable<Bed> GetAvailableBedsByHospital(int hospitalId, string? departmentName = null)
        {
            var query = context.Beds
                .Include(b => b.Department)
                .Where(b => b.Department.HospitalId == hospitalId && b.Status == "Available");

            if (!string.IsNullOrEmpty(departmentName))
            {
                query = query.Where(b => b.Department.Name == departmentName);
            }

            return query.ToList();
        }

    }
}
