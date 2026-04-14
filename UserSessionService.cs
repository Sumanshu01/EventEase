using System;
using System.Collections.Generic;
using EventEase.Models;

namespace EventEase.Services
{
    /// <summary>
    /// Manages user session state across the application.
    /// Registered as a scoped service so state persists for the duration of a browser session.
    /// </summary>
    public class UserSessionService
    {
        // ── Current User ──────────────────────────────────────────────────────────
        public string? UserName { get; private set; }
        public string? UserEmail { get; private set; }
        public bool IsLoggedIn => !string.IsNullOrEmpty(UserEmail);

        // ── Registered Events ─────────────────────────────────────────────────────
        private readonly List<RegistrationModel> _userRegistrations = new();
        public IReadOnlyList<RegistrationModel> UserRegistrations => _userRegistrations.AsReadOnly();

        // ── Notifications ─────────────────────────────────────────────────────────
        public event Action? OnChange;

        // ── Session Methods ───────────────────────────────────────────────────────

        /// <summary>Signs a user into the session.</summary>
        public void SignIn(string name, string email)
        {
            UserName = name;
            UserEmail = email;
            NotifyStateChanged();
        }

        /// <summary>Clears the current user session.</summary>
        public void SignOut()
        {
            UserName = null;
            UserEmail = null;
            _userRegistrations.Clear();
            NotifyStateChanged();
        }

        /// <summary>Adds a new event registration to the session.</summary>
        public void AddRegistration(RegistrationModel registration)
        {
            _userRegistrations.Add(registration);
            NotifyStateChanged();
        }

        /// <summary>Removes a registration by event ID.</summary>
        public bool CancelRegistration(int eventId)
        {
            var reg = _userRegistrations.Find(r => r.EventId == eventId);
            if (reg is null) return false;
            _userRegistrations.Remove(reg);
            NotifyStateChanged();
            return true;
        }

        /// <summary>Returns true if the current user is already registered for an event.</summary>
        public bool IsRegisteredFor(int eventId) =>
            _userRegistrations.Exists(r => r.EventId == eventId);

        /// <summary>Returns the registration record for a specific event, or null.</summary>
        public RegistrationModel? GetRegistration(int eventId) =>
            _userRegistrations.Find(r => r.EventId == eventId);

        // ── Internal ──────────────────────────────────────────────────────────────
        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
