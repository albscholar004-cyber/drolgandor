using DrolGandor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrolGandor.Infrastructure.Persistence.Configurations;

public class VillageConfiguration : IEntityTypeConfiguration<Village>
{
    public void Configure(EntityTypeBuilder<Village> builder)
    {
        builder.ToTable("Villages");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Name).IsRequired().HasMaxLength(48);
        builder.HasIndex(v => v.PlayerProfileId).IsUnique();

        builder.HasMany(v => v.Buildings)
            .WithOne(b => b.Village)
            .HasForeignKey(b => b.VillageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
