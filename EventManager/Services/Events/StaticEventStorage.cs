using EventManager.Models.Event;

namespace EventManager.Services.Events;

/// <summary>
/// Provides a static storage implementation for managing event data.
/// </summary>
public class StaticEventStorage : IEventStorage
{
    private static List<Event> _events = new();

    /// <inheritdoc/>
    public List<Event> Events => _events;
}