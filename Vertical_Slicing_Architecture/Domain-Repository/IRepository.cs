using System.Linq.Expressions;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Domain_Repository
{
    public interface IRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
        where TKey : notnull
    {
        // Queries

        IQueryable<TEntity> Query();

        IQueryable<TEntity> GetAll(
            bool trackChanges = false);

        IQueryable<TEntity> GetAllWithDeleted();

        IQueryable<TEntity> GetTableNoTracking();

        IQueryable<TEntity> GetTable();

        IQueryable<TEntity> Get(
            Expression<Func<TEntity, bool>> predicate,
            bool trackChanges = false);

        Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default);

        Task<TEntity?> GetByIDAsync(
            TKey id,
            CancellationToken cancellationToken = default);

        Task<TEntity?> GetWithIncludeAsync(
            TKey id,
            params string[] include);

        Task<TEntity?> GetWithIncludeAsync(
            TKey id,
            CancellationToken cancellationToken,
            params string[] include);


        // Commands

        Task AddAsync(
            TEntity entity,
            CancellationToken cancellationToken = default);

        Task AddRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default);

        void Update(TEntity entity);

        void UpdateInclude(
            TEntity entity,
            params string[] properties);


        // Soft Delete

        void Delete(TEntity entity);

        void DeleteRange(IEnumerable<TEntity> entities);


        // Hard Delete

        void HardDelete(TEntity entity);

        void HardDeleteRange(IEnumerable<TEntity> entities);


        // Save Changes

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}