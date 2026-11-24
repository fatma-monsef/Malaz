using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;


namespace Malaz.DAL.Repositories.Classes
{
    public class DepartmentRepository :GenericRepository<Department>, IDepartmentRepository
    {
        private readonly AppDbContext context;

        public DepartmentRepository(AppDbContext context) : base(context)
        {
            this.context = context;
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
                .FirstOrDefault(d => d.Id == departmentId);
        }

    }
}
