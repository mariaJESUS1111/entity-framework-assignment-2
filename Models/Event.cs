namespace EventHubApp.Models;

public class Event
{
    public int EventId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int MaxAttendees { get; set; }

    // Dependent side of 1:Many with Organizer
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
}
