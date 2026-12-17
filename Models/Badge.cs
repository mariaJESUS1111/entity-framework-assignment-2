namespace EventHubApp.Models;

public class Badge
{
    public int BadgeId { get; set; }
    public string BadgeNumber { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; }
    public BadgeTier Tier { get; set; }

    // Dependent side of 1:1 with Attendee
    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = null!;
}
