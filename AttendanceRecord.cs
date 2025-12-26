namespace EventEaseApp;

/// <summary>
/// Represents an attendance record for a user at an event.
/// </summary>
public class AttendanceRecord
{
    /// <summary>Gets or sets the unique record identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the event ID.</summary>
    public int EventId { get; set; }

    /// <summary>Gets or sets the user's name.</summary>
    public required string UserName { get; set; }

    /// <summary>Gets or sets the user's email address.</summary>
    public required string UserEmail { get; set; }

    /// <summary>Gets or sets the user's phone number.</summary>
    public required string UserPhone { get; set; }

    /// <summary>Gets or sets the registration timestamp.</summary>
    public DateTime RegisteredAt { get; set; } = DateTime.Now;

    /// <summary>Gets or sets the check-in timestamp.</summary>
    public DateTime? CheckedInAt { get; set; }

    /// <summary>Gets or sets the check-out timestamp.</summary>
    public DateTime? CheckedOutAt { get; set; }

    /// <summary>Gets or sets whether the user attended the event.</summary>
    public bool IsAttended { get; set; }

    /// <summary>
    /// Gets the current attendance status.
    /// </summary>
    public string Status =>
        IsAttended ? "Attended" :
        CheckedInAt.HasValue ? "Checked In" :
        "Registered";

    /// <summary>
    /// Gets the duration in minutes between check-in and check-out.
    /// </summary>
    public int? DurationMinutes =>
        CheckedOutAt.HasValue && CheckedInAt.HasValue
            ? (int)(CheckedOutAt.Value - CheckedInAt.Value).TotalMinutes
            : null;
}
