using EventManager.Models.Event;

namespace EventManager.Services.Events;

public interface IEventStorage
{
    List<Event> Events { get; }
}