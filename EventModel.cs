namespace EventEaseApp;

/// <summary>
/// Represents an event in the EventEase system.
/// </summary>
public class Event
{
    /// <summary>Gets or sets the unique event identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the event name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the event date and time.</summary>
    public DateTime Date { get; set; }

    /// <summary>Gets or sets the event location.</summary>
    public required string Location { get; set; }
}