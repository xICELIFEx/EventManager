using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests;

public class StubEventStorage : IEventStorage
{
    private List<Event> _events = new ();
    public List<Event> Events => _events;
}