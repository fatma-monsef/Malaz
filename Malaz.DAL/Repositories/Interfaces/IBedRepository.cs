using Malaz.DAL.Entities;


namespace Malaz.DAL.Repositories.Interfaces
{
 public interface IBedRepository:IGenericRepository<Bed>
    {
        IEnumerable<Bed> GetAvailableBedsByDepartment(int departmentId);
        IEnumerable<Bed> GetBedsByStatus(string status);
        IEnumerable<Bed> GetAvailableBedsByHospital(int hospitalId, string? departmentName = null);
    }
}
