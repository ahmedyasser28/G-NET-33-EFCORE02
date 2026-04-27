using Microsoft.EntityFrameworkCore;

public class EventHubContext : DbContext
{
    public DbSet<Organizer> Organizers => Set<Organizer>();
    public DbSet<OrganizerProfile> Profiles => Set<OrganizerProfile>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Attendee> Attendees => Set<Attendee>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<Registration> Registrations => Set<Registration>();

    public EventHubContext()
    {
    }

    public EventHubContext(DbContextOptions<EventHubContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=EventHubApp.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Organizer>(entity =>
        {
            entity.ToTable("Organizers");

            entity.HasKey(o => o.Id);

            entity.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(o => o.CompanyName)
                .HasMaxLength(150);

            entity.HasOne(o => o.Profile)
                .WithOne(profile => profile.Organizer)
                .HasForeignKey<OrganizerProfile>(profile => profile.OrganizerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrganizerProfile>(entity =>
        {
            entity.ToTable("OrganizerProfiles");

            entity.Property(profile => profile.Bio)
                .HasMaxLength(500);

            entity.Property(profile => profile.WebsiteUrl)
                .HasMaxLength(250);

            entity.Property(profile => profile.LogoUrl)
                .HasMaxLength(250);
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.ToTable("Events");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            entity.HasOne(e => e.Organizer)
                .WithMany(o => o.Events)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ParentEvent)
                .WithMany(parent => parent.Sessions)
                .HasForeignKey(e => e.ParentEventId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property<DateTime>("CreatedAt");
            entity.Property<DateTime>("LastModified");
        });

        modelBuilder.ApplyConfiguration(new AttendeeConfig());
        modelBuilder.ApplyConfiguration(new BadgeConfig());
        modelBuilder.ApplyConfiguration(new RegistrationConfig());
    }
}
