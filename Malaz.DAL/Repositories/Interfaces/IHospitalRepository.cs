using Malaz.DAL.Entities;

namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IHospitalRepository : IGenericRepository<Hospital>
    {
        IEnumerable<Hospital> GetActiveHospitals();
        Hospital? GetHospitalWithDepartments(int hospitalId);
        IEnumerable<Hospital> GetActiveHospitalsWithDepartmentsAndBeds();

    }
}
