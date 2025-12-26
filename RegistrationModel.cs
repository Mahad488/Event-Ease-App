using System.ComponentModel.DataAnnotations;

namespace EventEaseApp;

/// <summary>
/// Validation model for event registration.
/// </summary>
public class RegistrationModel
{
    /// <summary>Gets or sets the registrant's full name.</summary>
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the registrant's email address.</summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the registrant's phone number.</summary>
    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    public string Phone { get; set; } = string.Empty;

    /// <summary>Gets or sets the event ID for registration.</summary>
    [Required(ErrorMessage = "Please select an event")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid event")]
    public int EventId { get; set; }

    /// <summary>Gets or sets the registration timestamp.</summary>
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
}
