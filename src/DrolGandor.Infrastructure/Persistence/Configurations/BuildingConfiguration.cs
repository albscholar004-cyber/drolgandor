using DrolGandor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrolGandor.Infrastructure.Persistence.Configurations;

public class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> builder)
    {
        builder.ToTable("Buildings");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Type).HasConversion<string>().HasMaxLength(32);

        builder.HasIndex(b => new { b.VillageId, b.GridX, b.GridY }).IsUnique();
    }
}
