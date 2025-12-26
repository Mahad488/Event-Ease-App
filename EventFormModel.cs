using System.ComponentModel.DataAnnotations;

namespace EventEaseApp;

/// <summary>
/// Validation model for event creation and editing.
/// </summary>
public class EventFormModel
{
    /// <summary>Gets or sets the event name.</summary>
    [Required(ErrorMessage = "Event name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Event name must be between 2 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the event date and time.</summary>
    [Required(ErrorMessage = "Event date is required")]
    [Range(typeof(DateTime), "2025-01-01", "2099-12-31", ErrorMessage = "Event date must be between 2025 and 2099")]
    public DateTime Date { get; set; } = DateTime.Now;

    /// <summary>Gets or sets the event location.</summary>
    [Required(ErrorMessage = "Event location is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Event location must be between 2 and 100 characters")]
    public string Location { get; set; } = string.Empty;
}
