using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BadgeConfig : IEntityTypeConfiguration<Badge>
{
    public void Configure(EntityTypeBuilder<Badge> builder)
    {
        builder.ToTable("Badges");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Number)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.IssuedAt)
            .IsRequired();

        builder.Property(b => b.Tier)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(b => b.Number)
            .IsUnique();
    }
}
