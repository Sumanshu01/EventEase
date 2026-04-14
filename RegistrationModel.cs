using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    /// <summary>
    /// Represents a user's registration for an event.
    /// </summary>
    public class RegistrationModel
    {
        public int Id { get; set; }

        public int EventId { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please indicate your dietary preferences.")]
        public string DietaryPreferences { get; set; } = "None";

        public bool AgreeToTerms { get; set; } = false;

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // For attendance tracking
        public bool HasAttended { get; set; } = false;
        public DateTime? CheckInTime { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}
