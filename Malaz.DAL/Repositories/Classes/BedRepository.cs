using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Enums;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.DAL.Repositories.Classes
{
    public class BedRepository : GenericRepository<Bed>, IBedRepository
    {
        public BedRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Bed>> GetAvailableBedsAsync(int departmentId, BedType bedType)
        {
            return await context.Set<Bed>()
                .Include(b => b.Department)
                .Where(b => b.DepartmentId == departmentId
                         && b.Department.IsActive
                         && b.BedType == bedType
                         && b.Status == BedStatus.Available)
                .ToListAsync();
        }
    }
}