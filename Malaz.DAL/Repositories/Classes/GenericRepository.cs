using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;

namespace Malaz.DAL.Repositories.Classes
{
public class GenericRepository<T> : IGenericRepository<T> where T : class 
    {
        protected readonly AppDbContext context;

        public GenericRepository(AppDbContext context)
        {
            this.context = context;
        }


        public IQueryable<T> Query()
        {
            return context.Set<T>();
        }

        public T? GetById(int id)
        {
            return context.Set<T>().Find(id);
        }

        public void Add(T entity)
        {
            context.Set<T>().Add(entity);
            
        }

        public void Update(T entity)
        {
            context.Set<T>().Update(entity);
            
        }

        public void Delete(T entity)
        {
            context.Set<T>().Remove(entity);
          
        }

        public void Save()
        {
            context.SaveChanges();
        }
    }

}
