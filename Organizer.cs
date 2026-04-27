using System.ComponentModel.DataAnnotations;

public class Organizer
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public string? CompanyName { get; set; }

    public bool IsVerified { get; set; }

    public OrganizerProfile? Profile { get; set; }

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
