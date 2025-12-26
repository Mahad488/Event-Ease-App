namespace EventEaseApp;

/// <summary>
/// Represents a user session in the EventEase system.
/// </summary>
public class UserSession
{
    /// <summary>Gets or sets the unique session identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the user's name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the user's email address.</summary>
    public required string Email { get; set; }

    /// <summary>Gets or sets the user's phone number.</summary>
    public required string Phone { get; set; }

    /// <summary>Gets or sets the session login timestamp.</summary>
    public DateTime LoginTime { get; set; } = DateTime.Now;

    /// <summary>Gets or sets the last activity timestamp.</summary>
    public DateTime? LastActivityTime { get; set; }

    /// <summary>Gets or sets a value indicating whether the session is active.</summary>
    public bool IsLoggedIn { get; set; } = true;
}
