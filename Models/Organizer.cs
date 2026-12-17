using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventHubApp.Models;

[Table("Eventorganizers")]
public class Organizer
{
    public int OrganizerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? CompanyName { get; set; }

    public bool IsVerified { get; set; }

    // Navigation properties (1:1 with OrganizerProfile, 1:Many with Event)
    public OrganizerProfile? Profile { get; set; }
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
