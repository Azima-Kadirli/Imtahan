using Imtahan.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imtahan.Configuration
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(50);
            builder.HasMany(c => c.Games).WithOne(c => c.Category).HasForeignKey(c => c.CategoryId).HasPrincipalKey(c => c.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
