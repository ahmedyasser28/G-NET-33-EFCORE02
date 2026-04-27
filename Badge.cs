public class Badge
{
    public int Id { get; set; }

    public string Number { get; set; } = null!;

    public DateTime IssuedAt { get; set; }

    public string Tier { get; set; } = null!; // Standard / VIP

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = null!;
}
