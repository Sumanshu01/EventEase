using System;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    /// <summary>
    /// Represents a single event in the EventEase application.
    /// </summary>
    public class EventModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required.")]
        [DataType(DataType.DateTime)]
        public DateTime EventDate { get; set; } = DateTime.Now.AddDays(7);

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
        public string Location { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "Capacity must be between 1 and 10,000.")]
        public int Capacity { get; set; } = 50;

        public int RegisteredCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public string Category { get; set; } = "General";

        public string OrganizerName { get; set; } = string.Empty;

        // Computed property
        public int AvailableSpots => Capacity - RegisteredCount;
        public bool IsFull => RegisteredCount >= Capacity;
        public double FillPercentage => Capacity > 0 ? (double)RegisteredCount / Capacity * 100 : 0;
    }
}
