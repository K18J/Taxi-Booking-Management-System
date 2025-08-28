using System.Linq.Expressions;

namespace TBS.DAL
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<List<TEntity>> GetAll();
        Task<TEntity> Find(Expression<Func<TEntity, bool>> predicate);
        Task<TEntity> FindLast(Expression<Func<TEntity, bool>> predicate);
        Task<List<TEntity>> FindList(Expression<Func<TEntity, bool>> predicate);
        Task<bool> IsExist(Expression<Func<TEntity, bool>> predicate);
        void Remove(TEntity entity);
        void Add(TEntity entity);
    }
}