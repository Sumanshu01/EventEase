# 🎟️ EventEase – Blazor Event Management App

A full-featured Blazor Server application for creating, browsing, and registering for events.  
Built across three activities using **Microsoft Copilot** as an AI coding assistant.

---

## Live Demo / Repository

> **GitHub URL:** *(replace with your public repo URL after uploading)*

---

## Project Structure

```
EventEase/
├── Models/
│   ├── EventModel.cs            # Core event data model with DataAnnotations
│   └── RegistrationModel.cs     # Attendee registration model with validation
├── Services/
│   ├── EventService.cs          # Singleton in-memory event store + business logic
│   └── UserSessionService.cs    # Scoped service for per-user session state
├── Components/
│   └── EventCard.razor          # Reusable event card with two-way data binding
├── Pages/
│   ├── EventList.razor          # /events and /events/{Category} – routable list page
│   ├── EventDetail.razor        # /event/{EventId:int} – full event detail & routing fix
│   ├── RegistrationForm.razor   # /register/{EventId:int} – validated registration form
│   └── AttendanceTracker.razor  # /attendance – check-in tracker with session state
├── Shared/
│   └── NavMenu.razor            # Sticky navigation bar with session-aware user display
├── wwwroot/css/
│   └── app.css                  # Complete responsive stylesheet
├── App.razor                    # Router with NotFound handler
└── Program.cs                   # Service registration (DI container setup)
```

---

## How to Run

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Any IDE (Visual Studio 2022, VS Code + C# Dev Kit, Rider)

### Steps

```bash
# 1. Clone the repository
git clone https://github.com/<your-username>/EventEase.git
cd EventEase

# 2. Restore packages and run
dotnet run

# 3. Open browser at https://localhost:5001
```

---

## Features by Activity

### Activity 1 – Foundational Components
| Feature | File |
|---|---|
| `EventModel` with DataAnnotations validation | `Models/EventModel.cs` |
| `EventCard` component with **two-way data binding** (`@bind-Value`, `EventChanged` callback) | `Components/EventCard.razor` |
| Inline edit/save flow on the card using a deep-copy pattern | `Components/EventCard.razor` |
| `EventList` page with category filter tabs | `Pages/EventList.razor` |

### Activity 2 – Debugging & Optimization
| Bug Fixed | Location | Fix Applied |
|---|---|---|
| `/events` returned 404 because `Category` was a required route param | `EventList.razor` | Changed `@page "/events/{Category}"` to two `@page` directives; made param nullable |
| Unknown event IDs threw `NullReferenceException` | `EventDetail.razor` | Added null-check and rendered a friendly 404 message |
| Router had no `<NotFound>` branch, causing blank pages | `App.razor` | Added `<NotFound>` with `LayoutView` |
| Input validation: `AgreeToTerms` bool can't use `[Required]` | `RegistrationForm.razor` | Added manual check before form submission |

### Activity 3 – Advanced Features
| Feature | File |
|---|---|
| `RegistrationForm` with full client-side validation, duplicate-check, async submit | `Pages/RegistrationForm.razor` |
| `UserSessionService` – scoped, event-driven state management | `Services/UserSessionService.cs` |
| Session auto-populates form fields for signed-in users | `RegistrationForm.razor` |
| `AttendanceTracker` – per-event check-in table with undo, live stats | `Pages/AttendanceTracker.razor` |
| `OnChange` event on session service drives real-time UI updates | `NavMenu.razor`, `AttendanceTracker.razor` |

---

## How Microsoft Copilot Assisted at Each Step

### Activity 1 – Generating Foundational Components

**Copilot's role:** Scaffolding and two-way data binding patterns.

I prompted Copilot with:
> *"Generate a Blazor component called EventCard that displays an event name, date, location, and capacity. It should support two-way data binding so a parent page can update the event."*

Copilot produced the initial `EventCard.razor` with `[Parameter]` properties and an `EventChanged` `EventCallback<T>`, which is the Blazor pattern for two-way binding on custom components. It also suggested the "defensive copy" technique (copying the model before editing so that cancelling does not mutate the original), which I would not have thought of immediately.

For `EventModel.cs`, Copilot generated all the DataAnnotations attributes (`[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`) in one pass, saving significant boilerplate time.

**Key insight Copilot provided:** Using `EventCallback<EventModel>` named `EventChanged` (matching the `Event` parameter name) is what enables the `@bind-Event` shorthand on the parent – Copilot explained this naming convention unprompted.

---

### Activity 2 – Debugging and Optimization

**Copilot's role:** Diagnosing routing bugs and suggesting null-safety patterns.

**Bug 1 – 404 on `/events`:**  
I pasted the error into Copilot:
> *"My Blazor page has `@page "/events/{Category}"` and navigating to `/events` gives a 404. How do I fix this?"*

Copilot immediately identified the problem: a single `@page` directive with a required segment means Blazor only registers that exact pattern. It suggested adding a second `@page "/events"` directive and making `Category` nullable (`string?`), which is exactly what I implemented.

**Bug 2 – NullReferenceException on unknown event IDs:**  
Copilot suggested checking `EventSvc.GetById(EventId)` for null and rendering a user-friendly "Event Not Found" block instead of letting the exception propagate. It also reminded me to override `OnParametersSet` (not `OnInitialized`) so the lookup re-runs when the URL parameter changes during client-side navigation.

**Optimization – input debouncing and `StateHasChanged`:**  
Copilot recommended using `await Task.Delay(800)` to simulate async operations and reminded me that when mutating state outside of a UI event handler (e.g., inside a timer or service callback), I must call `StateHasChanged()` manually to trigger a re-render. This pattern was applied in `AttendanceTracker` and `NavMenu`.

---

### Activity 3 – Advanced Features

**Copilot's role:** Architecture decisions, state service design, and validation edge cases.

**UserSessionService design:**  
I asked:
> *"How should I share state (logged-in user, their registrations) across multiple Blazor pages without a database?"*

Copilot recommended a scoped service with an `event Action? OnChange` notification pattern. The scoped lifetime (one instance per circuit/browser tab) was exactly what I needed. Copilot also pointed out I needed to subscribe to `OnChange` in `OnInitialized` and **unsubscribe** in `Dispose` to prevent memory leaks – a subtle bug I would likely have shipped.

**RegistrationForm – checkbox validation:**  
DataAnnotations' `[Required]` on a `bool` doesn't enforce `true` – it only checks that the field exists. Copilot flagged this and suggested the manual guard pattern:
```csharp
if (!registrationModel.AgreeToTerms) { showTermsError = true; return; }
```

**AttendanceTracker – check-in table:**  
Copilot generated the initial table structure, including the collapsible panel pattern (`expandedEvents` HashSet), the `row--checked-in` CSS class toggle, and the undo flow. It also reminded me to call `StateHasChanged()` after directly mutating a `RegistrationModel` property (since the model is not a Blazor parameter, the framework doesn't know it changed).

---

## Reflection

Microsoft Copilot accelerated development in three distinct ways across this project:

1. **Boilerplate elimination** – Models, validation attributes, and CRUD service methods that would have taken 30–45 minutes to write manually were generated in seconds, letting me focus on application logic.

2. **Bug diagnosis** – Pasting an error message or describing unexpected behaviour into Copilot consistently produced accurate root-cause analysis faster than searching documentation.

3. **Pattern awareness** – Copilot surfaced Blazor-specific patterns (naming conventions for two-way binding, `OnParametersSet` vs `OnInitialized`, memory-leak prevention with `IDisposable`) that are easy to miss when learning a new framework.

The most important skill when using Copilot was **prompt specificity**: vague prompts produced generic code, while prompts that included the component name, parameter types, and desired behaviour produced code that required minimal editing.

---

## License

MIT – feel free to use and adapt for your own projects.
#   E v e n t E a s e  
 