namespace EventHubApp.Models;

public class OrganizerProfile
{
    public int OrganizerProfileId { get; set; }
    public string? Biography { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? LogoUrl { get; set; }

    // Dependent side of 1:1 with Organizer
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
}
