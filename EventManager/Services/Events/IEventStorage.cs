using EventManager.Models.Event;

namespace EventManager.Services.Events;

/// <summary>
/// Defines the contract for storing and accessing event data.
/// </summary>
public interface IEventStorage
{
    /// <summary>
    /// Gets the collection of events stored in the event storage.
    /// </summary>
    /// <returns>A list of Event objects representing all stored events.</returns>
    List<Event> Events { get; }
}