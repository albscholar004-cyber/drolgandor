using DrolGandor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrolGandor.Infrastructure.Persistence.Configurations;

public class PlayerProfileConfiguration : IEntityTypeConfiguration<PlayerProfile>
{
    public void Configure(EntityTypeBuilder<PlayerProfile> builder)
    {
        builder.ToTable("PlayerProfiles");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.DisplayName).IsRequired().HasMaxLength(48);
        builder.HasIndex(p => p.UserId).IsUnique();

        builder.HasOne(p => p.Village)
            .WithOne(v => v.PlayerProfile)
            .HasForeignKey<Village>(v => v.PlayerProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
