using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.DAL.Repositories.Classes
{//الوحيد اللي مسموحله يتكلم مع context
    public class HospitalRepository : GenericRepository<Hospital>, IHospitalRepository
    {

      

        public HospitalRepository(AppDbContext context) : base(context)
        {
        }
        public IEnumerable<Hospital> GetActiveHospitals()
        {
            return context.Hospitals
                .Where(h => h.IsActive)
                .ToList();
        }

        public Hospital? GetHospitalWithDepartments(int hospitalId)
        {
            return context.Hospitals
                .Include(h => h.Departments) 
                .FirstOrDefault(h => h.Id == hospitalId);
        }

        public IEnumerable<Hospital> GetActiveHospitalsWithDepartmentsAndBeds()
        {
            return context.Hospitals
                .Where(h => h.IsActive)
                .Include(h => h.Departments)
                    .ThenInclude(d => d.Beds)
                .ToList();
        }


    }
}
