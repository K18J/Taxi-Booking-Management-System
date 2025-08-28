using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace TBS.DAL
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly DbSet<TEntity> _entities;
        private readonly TaxiDbContext _taxiContext;

        public GenericRepository(TaxiDbContext assetContext)
        {
            _taxiContext = assetContext;
            _entities = _taxiContext.Set<TEntity>();
        }

        public async Task<List<TEntity>> GetAll()
        {
            return await _entities.ToListAsync();
        }


        public async Task<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
        {
            return await _entities.Where(predicate).FirstOrDefaultAsync();
        }

        public async Task<TEntity> FindLast(Expression<Func<TEntity, bool>> predicate)
        {
            return await _entities.Where(predicate).LastOrDefaultAsync();
        }

        public async Task<List<TEntity>> FindList(Expression<Func<TEntity, bool>> predicate)
        {
            return await _entities.Where(predicate).ToListAsync();
        }

        public async Task<bool> IsExist(Expression<Func<TEntity, bool>> predicate)
        {
            return await _entities.AnyAsync(predicate);
        }

        public void Remove(TEntity entity)
        {
            _entities.Remove(entity);
        }

        public void Add(TEntity entity)
        {
            _entities.Add(entity);
        }
    }
}

