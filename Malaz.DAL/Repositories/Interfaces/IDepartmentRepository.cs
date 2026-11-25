using Malaz.DAL.Entities;

namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        IEnumerable<Department> GetDepartmentsByHospitalId(int hospitalId);
        Department? GetDepartmentWithBeds(int departmentId);
        IEnumerable<string> GetDistinctDepartmentNames();
    }
}
