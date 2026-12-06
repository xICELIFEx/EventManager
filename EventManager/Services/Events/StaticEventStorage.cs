using EventManager.Models.Event;

namespace EventManager.Services.Events;

public class StaticEventStorage : IEventStorage
{
    private static List<Event> _events = new();

    public List<Event> Events => _events;
}