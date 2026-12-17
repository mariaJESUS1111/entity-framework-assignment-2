using EventHubApp.Data;
using EventHubApp.Models;
using Microsoft.EntityFrameworkCore;

using var context = new EventHubContext();

bool created = context.Database.EnsureCreated();
Console.WriteLine(created
    ? "Database 'EventHubDb' created successfully."
    : "Database 'EventHubDb' already exists.");

if (!context.Organizers.Any() && !context.Attendees.Any())
{
    var organizer = new Organizer
    {
        Name = "Salma Hassan",
        CompanyName = "Alex Tech Hub",
        IsVerified = true,
        Profile = new OrganizerProfile
        {
            Biography = "Hosting developer meetups and workshops.",
            WebsiteUrl = "https://alextechhub.example.com",
            LogoUrl = "https://alextechhub.example.com/logo.png"
        },
        Events = new List<Event>
        {
            new Event
            {
                Title = ".NET & EF Core Workshop",
                Description = "Hands-on session on data modeling and EF Core.",
                StartDate = new DateTime(2027, 1, 15, 10, 0, 0),
                EndDate = new DateTime(2027, 1, 15, 16, 0, 0),
                MaxAttendees = 80
            }
        }
    };

    var attendee = new Attendee
    {
        FullName = "Omar Mansour",
        Email = "omar.mansour@example.com",
        Street = "14 El-Geish Road",
        City = "Alexandria",
        Country = "Egypt",
        PostalCode = "21526",
        Badge = new Badge
        {
            BadgeNumber = "EH-0001",
            IssuedDate = DateTime.UtcNow,
            Tier = BadgeTier.VIP
        }
    };

    context.Organizers.Add(organizer);
    context.Attendees.Add(attendee);
    context.SaveChanges();
    Console.WriteLine("Seed data inserted.");
}

var organizers = context.Organizers
    .Include(o => o.Profile)
    .Include(o => o.Events)
    .ToList();

foreach (var org in organizers)
{
    Console.WriteLine($"\nOrganizer: {org.Name} | Company: {org.CompanyName ?? "N/A"} | Verified: {org.IsVerified}");
    Console.WriteLine($"  Profile Website: {org.Profile?.WebsiteUrl}");
    foreach (var ev in org.Events)
    {
        Console.WriteLine($"  Event: {ev.Title} (Max: {ev.MaxAttendees}, Starts: {ev.StartDate:yyyy-MM-dd})");
    }
}

var attendees = context.Attendees
    .Include(a => a.Badge)
    .ToList();

foreach (var att in attendees)
{
    Console.WriteLine($"\nAttendee: {att.FullName} <{att.Email}>");
    Console.WriteLine($"  FullAddress (NotMapped): {att.FullAddress}");
    Console.WriteLine($"  Badge: {att.Badge?.BadgeNumber} | Tier: {att.Badge?.Tier}");
}
