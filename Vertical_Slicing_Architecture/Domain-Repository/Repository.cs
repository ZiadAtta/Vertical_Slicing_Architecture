using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Vertical_Slicing_Architecture.Database;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Domain_Repository
{
    public class Repository<Entity, TKey> : IRepository<Entity, TKey> where Entity : BaseEntity<TKey>
    {
        protected readonly Context _context;
        protected readonly DbSet<Entity> _dbSet;

        public Repository(Context context)
        {
            _context = context;
            _dbSet = _context.Set<Entity>();
        }

        #region Queries (Reads)

        /// <summary>
        /// returns the underlying DbSet as Queryable.
        /// </summary>
        public IQueryable<Entity> Query()
        {
            return _dbSet;
        }

        /// <summary>
        /// Gets all entities (not deleted). 
        /// Use trackChanges = false for read-only lists (Performance boost).
        /// </summary>
        public IQueryable<Entity> GetAll(bool trackChanges = false)
        {
            var query = trackChanges ? _dbSet : _dbSet.AsNoTracking();
            return query.Where(x => !x.Deleted);
        }

        public IQueryable<Entity> Get(Expression<Func<Entity, bool>> predicate, bool trackChanges = false)
        {
            var query = trackChanges ? _dbSet : _dbSet.AsNoTracking();
            return query.Where(x => !x.Deleted).Where(predicate);
        }

        public IQueryable<Entity> GetAllWithDeleted()
        {
            return _dbSet.AsNoTracking();
        }

        public async Task<Entity?> GetByIDAsync(TKey id)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id.Equals(id));
        }

        public async Task<bool> AnyAsync(Expression<Func<Entity, bool>> predicate)
        {
            return await _dbSet.Where(x => !x.Deleted).AnyAsync(predicate);
        }

        public async Task<Entity?> GetWithIncludeAsync(TKey id, params string[] include)
        {
            IQueryable<Entity> query = _dbSet;

            foreach (var prop in include)
            {
                query = query.Include(prop);
            }

            return await query.FirstOrDefaultAsync(x => x.Id.Equals(id));
        }
        public IQueryable<Entity> GetTableNoTracking()
        {
            return _dbSet.AsNoTracking().Where(x => !x.Deleted);
        }
        public IQueryable<Entity> GetTable()
        {
            return _dbSet.Where(x => !x.Deleted);
        }
        #endregion

        #region Commands (Writes - No SaveChanges Here!)

        public async Task AddAsync(Entity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<Entity> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }

        public void Update(Entity entity)
        {
            // If the entity was loaded from the DB in this request (Tracked), 
            // EF Core already knows it's modified. This line is safe for both 
            // Tracked and Detached entities.
            _dbSet.Update(entity);
        }

        public void Delete(Entity entity)
        {
            // Soft Delete
            entity.Deleted = true;
            // If the entity is tracked, EF detects the change to 'Deleted' automatically.
            // If it's detached, we attach it and mark it modified.
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
                _context.Entry(entity).State = EntityState.Modified;
            }
        }

        public void DeleteRange(IEnumerable<Entity> entities)
        {
            foreach (var entity in entities)
            {
                entity.Deleted = true;
            }
        }

        public void HardDelete(Entity entity)
        {
            _dbSet.Remove(entity);
        }

        public void HardDeleteRange(IEnumerable<Entity> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        #endregion

        #region Transaction Commit

        /// <summary>
        /// This must be called explicitly by the Handler/UnitOfWork 
        /// to commit changes to the database.
        /// </summary>
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


        #endregion

        public Task<Entity> GetByIDAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateInclude(Entity entity, params string[] properties)
        {
            var entry = _context.Entry(entity);

            if (entry.State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
                entry = _context.Entry(entity);
            }

            foreach (var prop in properties)
            {
                entry.Property(prop).IsModified = true;
            }

        }

        void IRepository<Entity, TKey>.UpdateInclude(Entity entity, params string[] properties)
        {
            var entry = _context.Entry(entity);

            if (entry.State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
                entry = _context.Entry(entity);
            }

            foreach (var prop in properties)
            {
                entry.Property(prop).IsModified = true;
            }
        }


    }
}
