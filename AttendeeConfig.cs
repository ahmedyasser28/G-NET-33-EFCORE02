using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AttendeeConfig : IEntityTypeConfiguration<Attendee>
{
    public void Configure(EntityTypeBuilder<Attendee> builder)
    {
        builder.ToTable("Attendees");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(a => a.Email)
            .IsUnique();

        builder.OwnsOne(a => a.Address, owned =>
        {
            owned.Property(address => address.Street)
                .HasMaxLength(200);

            owned.Property(address => address.City)
                .HasMaxLength(100);

            owned.Property(address => address.Country)
                .HasMaxLength(100);

            owned.Property(address => address.PostalCode)
                .HasMaxLength(20);
        });

        builder.HasOne(a => a.Badge)
            .WithOne(b => b.Attendee)
            .HasForeignKey<Badge>(b => b.AttendeeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
