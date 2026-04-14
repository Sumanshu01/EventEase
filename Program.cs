// Program.cs – EventEase Blazor Server entry point
// Services registered here are available app-wide via dependency injection.

using EventEase.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

var builder = WebApplication.CreateBuilder(args);

// Add Blazor Server services
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ── EventEase services ────────────────────────────────────────────────────────

// EventService is Singleton: all users share the same in-memory event list.
builder.Services.AddSingleton<EventService>();

// UserSessionService is Scoped: each browser session gets its own instance,
// giving us per-user state without a database.
builder.Services.AddScoped<UserSessionService>();

// ─────────────────────────────────────────────────────────────────────────────

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
