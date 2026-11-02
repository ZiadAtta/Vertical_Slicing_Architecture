using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Database
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(Context).Assembly);
        }
    }
}
