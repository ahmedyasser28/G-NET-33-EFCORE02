using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class OrganizerProfile
{
    [Key, ForeignKey("Organizer")]
    public int OrganizerId { get; set; }

    [MaxLength(500)]
    public string? Bio { get; set; }

    public string? WebsiteUrl { get; set; }

    public string? LogoUrl { get; set; }

    public Organizer Organizer { get; set; } = null!;
}
