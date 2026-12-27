using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

public class DeleteEventTests
{
    [Fact]
    public void DeleteEventById_AddAndDelete_EventsAreDeleted()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);

        // Act
        var created1 = EventsHelper.CreateEvent(service, "Test DeleteEventById 1", "Test Description 1", startAt, endAt);
        Assert.NotNull(created1);

        var result = service.DeleteEvent(created1.Id);
        var deletedEvent = service.GetEventById(created1.Id);

        // Assert
        Assert.True(result);
        Assert.True(deletedEvent == null);
    }

    [Fact]
    public void DeleteEventWithIncorrectId_Delete_ServiceReturnsFalse()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        // Act
        var result = service.DeleteEvent(10);

        // Assert
        Assert.True(!result);
    }

    [Fact]
    public void DeleteSimilarEventById_AddAndDelete_EventsAreDeleted()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto1 = new EventRequestDto()
        {
            Title = "Test DeleteSimilarEventById 1",
            Description = "Test Description 1",
            StartAt = startAt,
            EndAt = endAt,
        };

        // Act
        var created1 = service.CreateEvent(eventDto1);
        var created2 = EventsHelper.CreateEvent(service, "Test DeleteSimilarEventById 2", "Test Description 2", startAt, endAt);

        Assert.NotNull(created1);
        Assert.NotNull(created2);
        service.UpdateEvent(created2.Id, eventDto1);

        var result = service.DeleteEvent(created2.Id);
        var get1 = service.GetEventById(created1.Id);

        // Assert
        Assert.True(result);
        Assert.True(get1 != null);
    }
}