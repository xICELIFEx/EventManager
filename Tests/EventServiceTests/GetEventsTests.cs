using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

public class GetEventsTests
{
    [Fact]
    public void GetAllEvent_Succeeds()
    {
        // Arrange
        var service = new EventService();

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto1 = new EventRequestDto()
        {
            Title = "Test GetAllEvent 1", Description = "Test Description 1", StartAt = startAt, EndAt = endAt,
        };
        var eventDto2 = new EventRequestDto()
        {
            Title = "Test GetAllEvent 2", Description = "Test Description 2", StartAt = startAt, EndAt = endAt,
        };
        var eventDto3 = new EventRequestDto()
        {
            Title = "Test GetAllEvent 3", Description = "Test Description 3", StartAt = startAt, EndAt = endAt,
        };

        // Act
        var created1 = service.CreateEvent(eventDto1);
        var created2 = service.CreateEvent(eventDto2);
        var created3 = service.CreateEvent(eventDto3);

        var result = service.GetEvents(1, 10);

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(result != null && result.Count != 0, $"result is null or empty");

        // Cleanup
        // TODO: Change test after remove static from service
        service.DeleteEvent(created1.Id);
        service.DeleteEvent(created2.Id);
        service.DeleteEvent(created3.Id);
    }

    [Fact]
    public void GetEventById_AddAndGet_EventsAreEquals()
    {
        // Arrange
        var service = new EventService();

        var title = "Test GetEventById";
        var description = "Test Description";
        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto = new EventRequestDto()
        {
            Title = title, Description = description, StartAt = startAt, EndAt = endAt,
        };

        // Act
        var created = service.CreateEvent(eventDto);
        Event? result = null;
        if (created != null)
        {
            result = service.GetEventById(created.Id);
        }

        // Assert
        Assert.NotNull(created);
        Assert.NotNull(result);
        Assert.Equal(result, created, (expectedEvent, actualEvent) => actualEvent == expectedEvent);

        // Cleanup
        // TODO: Change test after remove static from service
        service.DeleteEvent(created.Id);
        service.DeleteEvent(result.Id);
    }

    [Fact]
    public void GetEventById_GetWithNonExistentId_EventsAreNotReturned()
    {
        // Arrange
        var service = new EventService();

        // Act
        var result = service.GetEventById(-10);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void FilterByName_AddSomeEventFilter_ReturnOnlyFilteredEvents()
    {
        // Arrange
        var service = new EventService();

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto1 = new EventRequestDto()
        {
            Title = "FilterByName First", Description = "Test Description 1", StartAt = startAt, EndAt = endAt,
        };
        var eventDto2 = new EventRequestDto()
        {
            Title = "FilterByName Second 1", Description = "Test Description 2", StartAt = startAt, EndAt = endAt,
        };
        var eventDto3 = new EventRequestDto()
        {
            Title = "FilterByName Second 2", Description = "Test Description 3", StartAt = startAt, EndAt = endAt,
        };

        // Act
        var created1 = service.CreateEvent(eventDto1);
        var created2 = service.CreateEvent(eventDto2);
        var created3 = service.CreateEvent(eventDto3);

        var result = service.GetEvents(1, 10, title: "Second");

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(result != null && result.Count == 2, $"result is null or empty");

        // Cleanup
        // TODO: Change test after remove static from service
        service.DeleteEvent(created1.Id);
        service.DeleteEvent(created2.Id);
        service.DeleteEvent(created3.Id);
    }

    [Fact]
    public void FilterByDate_AddSomeEventFilter_ReturnOnlyFilteredEvents()
    {
        // Arrange
        var service = new EventService();

        var startAt1 = new DateTime(2045, 10, 20);
        var endAt1 = new DateTime(2045, 10, 21);

        var startAt2 = new DateTime(2005, 11, 10);
        var endAt2 = new DateTime(2005, 11, 25);

        var eventDto1 = new EventRequestDto()
        {
            Title = "FilterByStartDate 1", Description = "Test Description 1", StartAt = startAt1, EndAt = endAt1,
        };
        var eventDto2 = new EventRequestDto()
        {
            Title = "FilterByStartDate 2", Description = "Test Description 2", StartAt = startAt1, EndAt = endAt2,
        };
        var eventDto3 = new EventRequestDto()
        {
            Title = "FilterByStartDate 3", Description = "Test Description 3", StartAt = startAt2, EndAt = endAt2,
        };

        // Act
        var created1 = service.CreateEvent(eventDto1);
        var created2 = service.CreateEvent(eventDto2);
        var created3 = service.CreateEvent(eventDto3);

        var resultFrom = service.GetEvents(1, 10, fromDate: startAt1);
        var resultTo = service.GetEvents(1, 10, toDate: endAt2);
        var resultFromTo = service.GetEvents(1, 10, fromDate: startAt1, toDate: endAt2);

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(resultFrom != null && resultFrom.Count == 2, $"resultFrom is null or empty");
        Assert.True(resultTo != null && resultTo.Count == 2, $"resultTo is null or empty");
        Assert.True(resultFromTo != null && resultFromTo.Count == 1, $"resultFromTo is null or empty");

        // Cleanup
        // TODO: Change test after remove static from service
        service.DeleteEvent(created1.Id);
        service.DeleteEvent(created2.Id);
        service.DeleteEvent(created3.Id);
    }

    [Fact]
    public void FilterByTitleAndDate_AddSomeEventFilter_ReturnOnlyFilteredEvents()
    {
        // Arrange
        var service = new EventService();

        var startAt1 = new DateTime(2045, 10, 20);
        var endAt1 = new DateTime(2045, 10, 21);

        var startAt2 = new DateTime(2005, 11, 10);
        var endAt2 = new DateTime(2005, 11, 25);

        var eventDto1 = new EventRequestDto()
        {
            Title = "FilterByTitleAndDate 1", Description = "Test Description 1", StartAt = startAt1, EndAt = endAt1,
        };
        var eventDto2 = new EventRequestDto()
        {
            Title = "FilterByTitleAndDate 2", Description = "Test Description 2", StartAt = startAt2, EndAt = endAt2,
        };
        var eventDto3 = new EventRequestDto()
        {
            Title = "FilterByTitleAndDate 3", Description = "Test Description 3", StartAt = startAt2, EndAt = endAt2,
        };

        // Act
        var created1 = service.CreateEvent(eventDto1);
        var created2 = service.CreateEvent(eventDto2);
        var created3 = service.CreateEvent(eventDto3);

        var result = service.GetEvents(1, 10, title: "ByTitleAndDate 3", fromDate: startAt2);

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(result != null && result.Count == 1, $"resultFrom is null or empty");

        // Cleanup
        // TODO: Change test after remove static from service
        service.DeleteEvent(created1.Id);
        service.DeleteEvent(created2.Id);
        service.DeleteEvent(created3.Id);
    }

    [Fact]
    public void Paging_AddSomeEventGet_ReturnCorrectPages()
    {
        // Arrange
        var service = new EventService();

        var startAt = new DateTime(2045, 10, 20);
        var endAt = new DateTime(2045, 10, 21);

        var eventDto1 = new EventRequestDto()
        {
            Title = "Paging 1", Description = "Test Description 1", StartAt = startAt, EndAt = endAt,
        };
        var eventDto2 = new EventRequestDto()
        {
            Title = "Paging 2", Description = "Test Description 2", StartAt = startAt, EndAt = endAt,
        };
        var eventDto3 = new EventRequestDto()
        {
            Title = "Paging 3", Description = "Test Description 3", StartAt = startAt, EndAt = endAt,
        };
        var eventDto4 = new EventRequestDto()
        {
            Title = "Paging 4", Description = "Test Description 4", StartAt = startAt, EndAt = endAt,
        };
        var eventDto5 = new EventRequestDto()
        {
            Title = "Paging 5", Description = "Test Description 5", StartAt = startAt, EndAt = endAt,
        };
        var eventDto6 = new EventRequestDto()
        {
            Title = "Paging 6", Description = "Test Description 6", StartAt = startAt, EndAt = endAt,
        };
        var eventDto7 = new EventRequestDto()
        {
            Title = "Paging 7", Description = "Test Description 7", StartAt = startAt, EndAt = endAt,
        };
        var eventDto8 = new EventRequestDto()
        {
            Title = "Paging 8", Description = "Test Description 8", StartAt = startAt, EndAt = endAt,
        };
        var eventDto9 = new EventRequestDto()
        {
            Title = "Paging 9", Description = "Test Description 9", StartAt = startAt, EndAt = endAt,
        };
        var eventDto10 = new EventRequestDto()
        {
            Title = "Paging 10", Description = "Test Description 10", StartAt = startAt, EndAt = endAt,
        };

        // Act
        var created1 = service.CreateEvent(eventDto1);
        var created2 = service.CreateEvent(eventDto2);
        var created3 = service.CreateEvent(eventDto3);
        var created4 = service.CreateEvent(eventDto4);
        var created5 = service.CreateEvent(eventDto5);
        var created6 = service.CreateEvent(eventDto6);
        var created7 = service.CreateEvent(eventDto7);
        var created8 = service.CreateEvent(eventDto8);
        var created9 = service.CreateEvent(eventDto9);
        var created10 = service.CreateEvent(eventDto10);

        var result = service.GetEvents(3, 3);

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(result != null && result.Count == 3, $"result is null or empty");
        Assert.Equal(result[0], created7);
        Assert.Equal(result[1], created8);
        Assert.Equal(result[2], created9);

        // Cleanup
        // TODO: Change test after remove static from service
        service.DeleteEvent(created1.Id);
        service.DeleteEvent(created2.Id);
        service.DeleteEvent(created3.Id);
        service.DeleteEvent(created4.Id);
        service.DeleteEvent(created5.Id);
        service.DeleteEvent(created6.Id);
        service.DeleteEvent(created7.Id);
        service.DeleteEvent(created8.Id);
        service.DeleteEvent(created9.Id);
        service.DeleteEvent(created10.Id);
    }
    //
    // [Fact]
    // public void Test1()
    // {
    // }
    //
    // [Fact]
    // public void Test1()
    // {
    // }
}