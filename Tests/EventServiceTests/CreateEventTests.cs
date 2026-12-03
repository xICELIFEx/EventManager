using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

public class CreateEventTests
{
    [Fact]
    public void CreateEvent_WithValidDto_Succeeds()
    {
        // Arrange
        var service = new EventService();

        var title = "Test CreateEvent";
        var description = "Test Description";
        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto = new EventRequestDto()
        {
            Title = title, Description = description, StartAt = startAt, EndAt = endAt,
        };
        var eventModel = new Event(title, description, startAt, endAt);

        // Act
        var result = service.CreateEvent(eventDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(result, eventModel, (expectedEvent, actualEvent) =>
            actualEvent.Title.Equals(expectedEvent.Title) &&
            actualEvent.Description.Equals(expectedEvent.Description) &&
            actualEvent.StartAt.Equals(expectedEvent.StartAt) &&
            actualEvent.EndAt.Equals(expectedEvent.EndAt));
    }

    [Fact]
    public void CreateEvent_WithDuplicateDto_NotCreated()
    {
        // Arrange
        var service = new EventService();

        var title = "Test CreateEvent WithDuplicateDto";
        var description = "Test Description";
        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto = new EventRequestDto()
        {
            Title = title, Description = description, StartAt = startAt, EndAt = endAt,
        };

        // Act
        var firstAdd = service.CreateEvent(eventDto);
        var result = service.CreateEvent(eventDto);

        // Assert
        Assert.Null(result);
    }
}