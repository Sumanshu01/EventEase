using System;
using System.Collections.Generic;
using System.Linq;
using EventEase.Models;

namespace EventEase.Services
{
    /// <summary>
    /// In-memory data store and business logic for EventEase events.
    /// Registered as a singleton so all sessions share the same event data.
    /// </summary>
    public class EventService
    {
        private readonly List<EventModel> _events;
        private int _nextId = 5;

        public EventService()
        {
            // Seed data
            _events = new List<EventModel>
            {
                new EventModel
                {
                    Id = 1, Name = "Tech Summit 2025", Category = "Technology",
                    Description = "Annual gathering of technology leaders discussing AI, cloud, and the future of software.",
                    EventDate = DateTime.Now.AddDays(14), Location = "Convention Center, Hall A",
                    Capacity = 300, RegisteredCount = 212, OrganizerName = "TechCorp Inc.", IsActive = true
                },
                new EventModel
                {
                    Id = 2, Name = "Blazor Deep Dive Workshop", Category = "Workshop",
                    Description = "Hands-on full-day workshop covering Blazor Server, WebAssembly, and component patterns.",
                    EventDate = DateTime.Now.AddDays(21), Location = "Room 204, Innovation Hub",
                    Capacity = 40, RegisteredCount = 38, OrganizerName = "DotNet Community", IsActive = true
                },
                new EventModel
                {
                    Id = 3, Name = "Startup Networking Night", Category = "Networking",
                    Description = "Connect with founders, investors, and industry professionals over drinks and conversation.",
                    EventDate = DateTime.Now.AddDays(7), Location = "The Loft, Downtown",
                    Capacity = 100, RegisteredCount = 67, OrganizerName = "StartupHub", IsActive = true
                },
                new EventModel
                {
                    Id = 4, Name = "UX Design Sprint", Category = "Design",
                    Description = "A two-day collaborative design sprint focused on user research and rapid prototyping.",
                    EventDate = DateTime.Now.AddDays(30), Location = "Design Studio, Floor 3",
                    Capacity = 25, RegisteredCount = 10, OrganizerName = "DesignWorks", IsActive = true
                }
            };
        }

        // ── Queries ───────────────────────────────────────────────────────────────

        public List<EventModel> GetAll() => _events.ToList();

        public List<EventModel> GetActive() => _events.Where(e => e.IsActive).ToList();

        public EventModel? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);

        public List<EventModel> GetByCategory(string category) =>
            _events.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<string> GetCategories() =>
            _events.Select(e => e.Category).Distinct().OrderBy(c => c).ToList();

        // ── Commands ──────────────────────────────────────────────────────────────

        public EventModel Add(EventModel evt)
        {
            evt.Id = _nextId++;
            _events.Add(evt);
            return evt;
        }

        public bool Update(EventModel updated)
        {
            var existing = _events.FirstOrDefault(e => e.Id == updated.Id);
            if (existing is null) return false;

            existing.Name = updated.Name;
            existing.Description = updated.Description;
            existing.EventDate = updated.EventDate;
            existing.Location = updated.Location;
            existing.Capacity = updated.Capacity;
            existing.Category = updated.Category;
            existing.OrganizerName = updated.OrganizerName;
            existing.IsActive = updated.IsActive;
            return true;
        }

        public bool Delete(int id)
        {
            var evt = _events.FirstOrDefault(e => e.Id == id);
            if (evt is null) return false;
            _events.Remove(evt);
            return true;
        }

        /// <summary>Increments registered count; returns false if event is full or not found.</summary>
        public bool RegisterAttendee(int eventId)
        {
            var evt = _events.FirstOrDefault(e => e.Id == eventId);
            if (evt is null || evt.IsFull) return false;
            evt.RegisteredCount++;
            return true;
        }

        /// <summary>Decrements registered count on cancellation.</summary>
        public bool CancelAttendee(int eventId)
        {
            var evt = _events.FirstOrDefault(e => e.Id == eventId);
            if (evt is null || evt.RegisteredCount <= 0) return false;
            evt.RegisteredCount--;
            return true;
        }
    }
}
