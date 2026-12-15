using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Vertical_Slicing_Architecture.Database;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Domain_Repository
{
    public class Repository<TEntity, TKey>
        : IRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
        where TKey : notnull
    {
        protected readonly Context _context;

        protected readonly DbSet<TEntity> _dbSet;

        public Repository(Context context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }


        #region Queries (Reads)

        public IQueryable<TEntity> Query()
        {
            return _dbSet;
        }

        public IQueryable<TEntity> GetAll(
            bool trackChanges = false)
        {
            return trackChanges
                ? _dbSet
                : _dbSet.AsNoTracking();
        }

        public IQueryable<TEntity> Get(
            Expression<Func<TEntity, bool>> predicate,
            bool trackChanges = false)
        {
            return GetAll(trackChanges)
                .Where(predicate);
        }

        public IQueryable<TEntity> GetAllWithDeleted()
        {
            return _dbSet
                .IgnoreQueryFilters()
                .AsNoTracking();
        }

        public IQueryable<TEntity> GetTableNoTracking()
        {
            return GetAll(false);
        }

        public IQueryable<TEntity> GetTable()
        {
            return GetAll(true);
        }

        public async Task<TEntity?> GetByIDAsync(
            TKey id,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(
                x => x.Id.Equals(id),
                cancellationToken);
        }

        public async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(
                predicate,
                cancellationToken);
        }

        public Task<TEntity?> GetWithIncludeAsync(
            TKey id,
            params string[] include)
        {
            return GetWithIncludeAsync(
                id,
                CancellationToken.None,
                include);
        }

        public async Task<TEntity?> GetWithIncludeAsync(
            TKey id,
            CancellationToken cancellationToken,
            params string[] include)
        {
            IQueryable<TEntity> query = _dbSet;

            foreach (var property in include)
            {
                query = query.Include(property);
            }

            return await query.FirstOrDefaultAsync(
                x => x.Id.Equals(id),
                cancellationToken);
        }

        #endregion


        #region Commands (Writes)

        public async Task AddAsync(
            TEntity entity,
            CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(
                entity,
                cancellationToken);
        }

        public async Task AddRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default)
        {
            await _dbSet.AddRangeAsync(
                entities,
                cancellationToken);
        }

        public void Update(TEntity entity)
        {
            entity.UpdatedDate = DateTime.UtcNow;

            _dbSet.Update(entity);
        }

        public void UpdateInclude(
            TEntity entity,
            params string[] properties)
        {
            var entry = _context.Entry(entity);

            if (entry.State == EntityState.Detached)
            {
                entry.State = EntityState.Unchanged;
            }

            foreach (var property in properties)
            {
                entry.Property(property).IsModified = true;
            }

            entity.UpdatedDate = DateTime.UtcNow;

            entry.Property(x => x.UpdatedDate)
                .IsModified = true;
        }

        #endregion


        #region Soft Delete

        public void Delete(TEntity entity)
        {
            var entry = _context.Entry(entity);

            if (entry.State == EntityState.Detached)
            {
                entry.State = EntityState.Unchanged;
            }

            var now = DateTime.UtcNow;

            entity.Deleted = true;
            entity.DeletedDate = now;
            entity.UpdatedDate = now;

            entry.Property(x => x.Deleted)
                .IsModified = true;

            entry.Property(x => x.DeletedDate)
                .IsModified = true;

            entry.Property(x => x.UpdatedDate)
                .IsModified = true;
        }

        public void DeleteRange(
            IEnumerable<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                Delete(entity);
            }
        }

        #endregion


        #region Hard Delete

        public void HardDelete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public void HardDeleteRange(
            IEnumerable<TEntity> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        #endregion


        #region Save Changes

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(
                cancellationToken);
        }

        #endregion
    }
}