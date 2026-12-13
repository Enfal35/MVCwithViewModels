using MVCwithDB.Models;

namespace MVCwithViewModels.Services
{
    public abstract class BaseService<T> where T : class
    {
        public North DB;
        public BaseService() => DB = new North();
        public void Add(T entity)
        {
            DB.Set<T>().Add(entity);
            DB.SaveChanges();
        }
        public void Update(T entity)
        {
            DB.Set<T>().Update(entity);
            DB.SaveChanges();
        }
        public void Delete(T entity)
        {
            DB.Set<T>().Remove(entity);
            DB.SaveChanges();
        }
    }
}
