public class Attendee
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    // Owned type
    public Address? Address { get; set; }

    public Badge? Badge { get; set; }

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
