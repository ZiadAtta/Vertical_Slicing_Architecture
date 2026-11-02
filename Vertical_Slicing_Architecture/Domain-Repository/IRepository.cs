using System.Linq.Expressions;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Domain_Repository
{
    public interface IRepository<Entity, TKey> where Entity : BaseEntity<TKey>
    {
        IQueryable<Entity> Query();

        IQueryable<Entity> GetAll(bool trackChanges = false);

        IQueryable<Entity> GetAllWithDeleted();
        IQueryable<Entity> GetTableNoTracking();
        IQueryable<Entity> GetTable();
        IQueryable<Entity> Get(Expression<Func<Entity, bool>> predicate, bool trackChanges = false);

        Task<bool> AnyAsync(Expression<Func<Entity, bool>> predicate);

        Task<Entity?> GetByIDAsync(TKey id);

        Task<Entity?> GetWithIncludeAsync(TKey id, params string[] include);


        Task AddAsync(Entity entity);

        Task AddRangeAsync(IEnumerable<Entity> entities);


        void Update(Entity entity);

        void Delete(Entity entity); // Soft Delete

        void DeleteRange(IEnumerable<Entity> entities); // Soft Delete Range

        void HardDelete(Entity entity); // Physical Delete

        void HardDeleteRange(IEnumerable<Entity> entities); // Physical Delete Range


        Task SaveChangesAsync();

        void UpdateInclude(Entity entity, params string[] properties);


    }
}
