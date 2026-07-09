namespace EventEase.Models;

public static class EventStore
{
    private static readonly IReadOnlyList<EventItem> Events = new List<EventItem>
    {
        new()
        {
            Id = "summer-launch",
            Name = "Summer Launch",
            Date = "July 20, 2026",
            Location = "Seattle, WA",
            Description = "A vibrant evening event to introduce the newest experience.",
            Category = "Corporate"
        },
        new()
        {
            Id = "design-meetup",
            Name = "Design Meetup",
            Date = "August 2, 2026",
            Location = "Remote",
            Description = "A collaborative session focused on product and experience design.",
            Category = "Community"
        },
        new()
        {
            Id = "community-workshop",
            Name = "Community Workshop",
            Date = "August 15, 2026",
            Location = "Austin, TX",
            Description = "A hands-on workshop for planners and attendees alike.",
            Category = "Social"
        }
    };

    public static IReadOnlyList<EventItem> GetEvents() => Events;
}
