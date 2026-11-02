using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Database.Confirguartions
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(x => x.BirthDate)
                .IsRequired();

        }
    }
}
