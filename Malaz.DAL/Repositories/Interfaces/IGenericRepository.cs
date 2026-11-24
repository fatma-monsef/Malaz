

namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T>  where T: class
    {
          IQueryable<T> Query();
          T? GetById(int id);
          void Add(T entity);
          void Update(T entity);
          void Delete(T entity);
          void Save();
    }
}
