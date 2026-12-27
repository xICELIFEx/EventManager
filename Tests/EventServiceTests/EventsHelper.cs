using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

public static class EventsHelper
{
    public static List<Event?> CreateEvents(EventService service, int count, string titlePrefix, string descriptionPrefix, DateTime startAt, DateTime endAt)
    {
        var result = new List<Event?>();
        for (int i = 1; i <= count; i++)
        {
            var eventDto = new EventRequestDto()
            {
                Title = titlePrefix + $" {i.ToString()}",
                Description = descriptionPrefix + $" {i.ToString()}",
                StartAt = startAt,
                EndAt = endAt,
            };
            result.Add(service.CreateEvent(eventDto));
        }
        return result;
    }

    public static Event? CreateEvent(EventService service, string title, string description, DateTime startAt, DateTime endAt)
    {
        var eventDto = new EventRequestDto()
        {
            Title = title,
            Description = description,
            StartAt = startAt,
            EndAt = endAt,
        };
        return service.CreateEvent(eventDto);
    }
}