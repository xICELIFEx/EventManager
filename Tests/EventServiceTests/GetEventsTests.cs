using System.ComponentModel.DataAnnotations;
using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

public class GetEventsTests
{
    [Fact]
    public void GetAllEvent_Succeeds()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var created = EventsHelper.CreateEvents(service, 3, "Test GetAllEvent", "Test Description", startAt, endAt);

        // Act
        var result = service.GetEvents(1, 10);

        // Assert
        Assert.True(result != null && result.Total == 3, $"result is null or empty");
        Assert.True(created != null && created.Count == 3, $"created is null or empty");
        Assert.Equal(result.Events[0], created[0]);
        Assert.Equal(result.Events[1], created[1]);
        Assert.Equal(result.Events[2], created[2]);
    }

    [Fact]
    public void GetEventById_AddAndGet_EventsAreEquals()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var title = "Test GetEventById";
        var description = "Test Description";
        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);

        // Act
        var created = EventsHelper.CreateEvent(service, title, description, startAt, endAt);
        Assert.NotNull(created);
        Event? result = service.GetEventById(created.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(result, created);
    }

    [Fact]
    public void GetEventById_GetWithNonExistentId_EventsAreNotReturned()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        // Act
        var result = service.GetEventById(-10);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void FilterByNameWithCase_AddSomeEventFilter_ReturnOnlyFilteredEvents()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);

        // Act
        var created1 = EventsHelper.CreateEvent(service, "FilterByName First", "Test Description 1", startAt, endAt);
        var created2 = EventsHelper.CreateEvent(service, "FilterByName Second 1", "Test Description 2", startAt, endAt);
        var created3 = EventsHelper.CreateEvent(service, "FilterByName Second 2", "Test Description 3", startAt, endAt);

        var result = service.GetEvents(1, 10, title: "Second");

        // Assert
        Assert.True(result != null && result.Total == 2, $"result is null or empty");
        Assert.Equal(result.Events[0], created2);
        Assert.Equal(result.Events[1], created3);
    }

    [Fact]
    public void FilterByNameWithOutCase_AddSomeEventFilter_ReturnOnlyFilteredEvents()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);

        // Act
        var created1 = EventsHelper.CreateEvent(service, "FilterByName First", "Test Description 1", startAt, endAt);
        var created2 = EventsHelper.CreateEvent(service, "FilterByName Second 1", "Test Description 2", startAt, endAt);
        var created3 = EventsHelper.CreateEvent(service, "FilterByName Second 2", "Test Description 3", startAt, endAt);

        var result = service.GetEvents(1, 10, title: "seCOnd");

        // Assert
        Assert.True(result != null && result.Total == 2, $"result is null or empty");
        Assert.Equal(result.Events[0], created2);
        Assert.Equal(result.Events[1], created3);
    }

    [Fact]
    public void FilterByDate_AddSomeEventFilter_ReturnOnlyFilteredEvents()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt1 = new DateTime(2045, 10, 20);
        var endAt1 = new DateTime(2045, 10, 21);

        var startAt2 = new DateTime(2005, 11, 10);
        var endAt2 = new DateTime(2005, 11, 25);

        // Act
        var created1 = EventsHelper.CreateEvent(service, "FilterByStartDate 1", "Test Description 1", startAt1, endAt1);
        var created2 = EventsHelper.CreateEvent(service, "FilterByStartDate 2", "Test Description 2", startAt1, endAt2);
        var created3 = EventsHelper.CreateEvent(service, "FilterByStartDate 3", "Test Description 3", startAt2, endAt2);

        var resultFrom = service.GetEvents(1, 10, from: startAt1);
        var resultTo = service.GetEvents(1, 10, to: endAt2);
        var resultFromTo = service.GetEvents(1, 10, from: startAt1, to: endAt2);

        // Assert
        Assert.True(resultFrom != null && resultFrom.Total == 2, $"resultFrom is null or empty");
        Assert.Equal(resultFrom.Events[0], created1);
        Assert.Equal(resultFrom.Events[1], created2);
        Assert.True(resultTo != null && resultTo.Total == 2, $"resultTo is null or empty");
        Assert.Equal(resultTo.Events[0], created2);
        Assert.Equal(resultTo.Events[1], created3);
        Assert.True(resultFromTo != null && resultFromTo.Total == 1, $"resultFromTo is null or empty");
        Assert.Equal(resultFromTo.Events[0], created2);
    }

    [Fact]
    public void FilterByTitleAndDate_AddSomeEventFilter_ReturnOnlyFilteredEvents()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt1 = new DateTime(2045, 10, 20);
        var endAt1 = new DateTime(2045, 10, 21);

        var startAt2 = new DateTime(2005, 11, 10);
        var endAt2 = new DateTime(2005, 11, 25);

        // Act
        var created1 = EventsHelper.CreateEvent(service, "FilterByTitleAndDate 1", "Test Description 1", startAt1, endAt1);
        var created2 = EventsHelper.CreateEvent(service, "FilterByTitleAndDate 2", "Test Description 2", startAt2, endAt2);
        var created3 = EventsHelper.CreateEvent(service, "FilterByTitleAndDate 3", "Test Description 3", startAt2, endAt2);

        var result = service.GetEvents(1, 10, title: "ByTitleAndDate 3", from: startAt2);

        // Assert
        Assert.True(result != null && result.Total == 1, $"resultFrom is null or empty");
        Assert.Equal(result.Events[0], created3);
    }

    [Fact]
    public void Paging_AddSomeEventGet_ReturnCorrectPages()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt = new DateTime(2045, 10, 20);
        var endAt = new DateTime(2045, 10, 21);
        var created = EventsHelper.CreateEvents(service, 10, "Paging", "Test Description", startAt, endAt);

        // Act

        var result = service.GetEvents(3, 3);

        // Assert
        Assert.True(result != null && result.Total == 10, $"result is null or empty");
        Assert.Equal(result.Events[0], created[6]);
        Assert.Equal(result.Events[1], created[7]);
        Assert.Equal(result.Events[2], created[8]);
    }

    [Fact]
    public void EndGreaterThenStart_AddSomeEventFilter_ReturnOnlyFilteredEvents()
    {
        // Arrange
        var service = new EventService(new StubEventStorage());

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);

        var eventDto = new EventRequestDto()
        {
            Title = "EndGreaterThenStart",
            Description = "Test Description 1",
            StartAt = startAt,
            EndAt = endAt,
        };

        // Act
        var results = new List<ValidationResult>();
        var result = Validator.TryValidateObject(eventDto, new ValidationContext(eventDto), results, true);

        // Assert
        Assert.True(result);
    }
}