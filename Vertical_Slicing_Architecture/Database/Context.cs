using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Database
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(
            ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(
                typeof(Context).Assembly);

            ApplyGlobalQueryFilters(builder);
        }

        private static void ApplyGlobalQueryFilters(
            ModelBuilder builder)
        {
            foreach (var entityType in
                     builder.Model.GetEntityTypes())
            {
                if (entityType.BaseType != null ||
                    entityType.IsOwned())
                {
                    continue;
                }

                if (!InheritsFromBaseEntity(entityType.ClrType))
                {
                    continue;
                }

                var parameter = Expression.Parameter(
                    entityType.ClrType, "x");

                var deletedProperty = Expression.Property(
                    parameter,
                    nameof(BaseEntity<int>.Deleted));

                var condition = Expression.Not(
                    deletedProperty);

                var lambda = Expression.Lambda(
                    condition, parameter);

                entityType.SetQueryFilter(lambda);
            }
        }

        private static bool InheritsFromBaseEntity(Type type)
        {
            Type? currentType = type;

            while (currentType != null)
            {
                if (currentType.IsGenericType &&
                    currentType.GetGenericTypeDefinition()
                        == typeof(BaseEntity<>))
                {
                    return true;
                }

                currentType = currentType.BaseType;
            }

            return false;
        }
    }
}