using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

public class CreateEventTests
{
    [Fact]
    public void CreateEvent_WithValidDto_Succeeds()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var title = "Test CreateEvent";
        var description = "Test Description";
        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventModel = new Event(title, description, startAt, endAt);

        // Act
        var result = EventsHelper.CreateEvent(service, title, description, startAt, endAt);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(result, eventModel, (@event1, @event2) => event1.EqualsByFields(event2));
    }

    [Fact]
    public void CreateEvent_WithDuplicateDto_NotCreated()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var title = "Test CreateEvent WithDuplicateDto";
        var description = "Test Description";
        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);

        // Act
        var firstAdd = EventsHelper.CreateEvent(service, title, description, startAt, endAt);
        var result = EventsHelper.CreateEvent(service, title, description, startAt, endAt);

        // Assert
        Assert.Null(result);
    }
}