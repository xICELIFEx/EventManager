using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

// обновление события с некорректными датами (EndAt раньше StartAt). - невозможно проверить так как валидация модели производится средствами .Net
public class UpdateEventTests
{
    [Fact]
    public void UpdateEvent_CreateAndUpdate_EventUpdated()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto = new EventRequestDto()
        {
            Title = "UpdateEvent",
            Description = "Test Description",
            StartAt = startAt,
            EndAt = endAt,
        };

        var updatedTitle = "UpdateEvent Updated";
        var updatedDescription = "Test Description Updated";
        var startAtUpdated = new DateTime(2028, 12, 2);
        var endAtUpdated = new DateTime(2028, 12, 3);
        var updatedEventDto = new EventRequestDto()
        {
            Title = updatedTitle,
            Description = updatedDescription,
            StartAt = startAtUpdated,
            EndAt = endAtUpdated,
        };
        var updatedModel = new Event(updatedTitle, updatedDescription, startAtUpdated, endAtUpdated);

        // Act
        var created = service.CreateEvent(eventDto);

        Assert.NotNull(created);
        Event? result = service.UpdateEvent(created.Id, updatedEventDto);

        // Assert
        Assert.Equal(result, updatedModel, (@event1, @event2) => event1 != null && event1.EqualsByFields(event2));
    }

    [Fact]
    public void UpdateEventWithIncorrectId_CreateAndUpdate_EventNotUpdated()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var title = "UpdateEvent";
        var description = "Test Description";
        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto = new EventRequestDto()
        {
            Title = title,
            Description = description,
            StartAt = startAt,
            EndAt = endAt,
        };
        var eventModel = new Event(title, description, startAt, endAt);

        var updatedTitle = "UpdateEvent Updated";
        var updatedDescription = "Test Description Updated";
        var startAtUpdated = new DateTime(2028, 12, 2);
        var endAtUpdated = new DateTime(2028, 12, 3);
        var updatedEventDto = new EventRequestDto()
        {
            Title = updatedTitle,
            Description = updatedDescription,
            StartAt = startAtUpdated,
            EndAt = endAtUpdated,
        };

        // Act
        var created = service.CreateEvent(eventDto);

        var updated = service.UpdateEvent(-10, updatedEventDto);
        Assert.NotNull(created);
        Event? result = service.GetEventById(created.Id);

        // Assert
        Assert.Equal(result, eventModel, (@event1, @event2) => event1 != null && event1.EqualsByFields(event2));
        Assert.Null(updated);
    }
}