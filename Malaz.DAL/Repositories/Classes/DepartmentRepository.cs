using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Malaz.DAL.Repositories.Classes
{
    public class DepartmentRepository :GenericRepository<Department>, IDepartmentRepository
    {


        public DepartmentRepository(AppDbContext context) : base(context)
        {
        }

        public IEnumerable<Department> GetDepartmentsByHospitalId(int hospitalId)
        {
            return context.Departments
                .Where(d => d.HospitalId == hospitalId)
                .ToList();
        }

        public Department? GetDepartmentWithBeds(int departmentId)
        {
            return context.Departments
                .Include(d => d.Beds) 
                .FirstOrDefault(d => d.Id == departmentId);
        }

        public IEnumerable<string> GetDistinctDepartmentNames()
        {
            return context.Departments
                .Select(d => d.Name)
                .Distinct()
                .ToList();
        }

    }
}
