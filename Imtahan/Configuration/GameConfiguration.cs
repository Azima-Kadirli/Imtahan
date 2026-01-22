using Imtahan.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imtahan.Configuration
{
    public class GameConfiguration : IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.Property(g => g.Price).IsRequired().HasPrecision(10, 2);
            builder.Property(g => g.Title).IsRequired().HasMaxLength(100);
            builder.Property(g => g.Image).IsRequired();
            builder.HasOne(g => g.Category).WithMany(g => g.Games).HasForeignKey(g => g.CategoryId).HasPrincipalKey(g => g.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
