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

      

    }
}
