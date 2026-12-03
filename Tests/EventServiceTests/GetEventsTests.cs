using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

// Напишите тесты для сервиса EventService, покрывающие:
// Успешные сценарии:
// ------ создание события;
// ------ получение всех событий;
// ------ получение события по ID;
// обновление существующего события;
// удаление существующего события;
// ------ фильтрация по названию;
// ------ фильтрация по датам (startDate, endDate);
// пагинация событий;
// комбинированная фильтрация.
//     Неуспешные сценарии:
// ------ попытка получить событие с несуществующим ID;
// попытка обновить событие с несуществующим ID;
// ------ создание события с некорректными данными (если валидация в сервисе);
// обновление события с некорректными датами (EndAt раньше StartAt).

// Более краткий вариант: MethodName_Scenario_Outcome. Пример: Add_TwoNumbers_ReturnsSum.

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
        service.CreateEvent(eventDto1);
        service.CreateEvent(eventDto2);
        service.CreateEvent(eventDto3);

        var result = service.GetEvents(1, 10);

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(result != null && result.Count != 0, $"result is null or empty");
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
        Assert.Equal(result, created, (expectedEvent, actualEvent) =>
            actualEvent.Title.Equals(expectedEvent.Title) &&
            actualEvent.Description.Equals(expectedEvent.Description) &&
            actualEvent.StartAt.Equals(expectedEvent.StartAt) &&
            actualEvent.EndAt.Equals(expectedEvent.EndAt));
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
        service.CreateEvent(eventDto1);
        service.CreateEvent(eventDto2);
        service.CreateEvent(eventDto3);

        var result = service.GetEvents(1, 10, title: "Second");

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(result != null && result.Count == 2, $"result is null or empty");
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
        service.CreateEvent(eventDto1);
        service.CreateEvent(eventDto2);
        service.CreateEvent(eventDto3);

        var resultFrom = service.GetEvents(1, 10, fromDate: startAt1);
        var resultTo = service.GetEvents(1, 10, toDate: endAt2);
        var resultFromTo = service.GetEvents(1, 10, fromDate: startAt1, toDate: endAt2);

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(resultFrom != null && resultFrom.Count == 2, $"resultFrom is null or empty");
        Assert.True(resultTo != null && resultTo.Count == 2, $"resultTo is null or empty");
        Assert.True(resultFromTo != null && resultFromTo.Count == 1, $"resultFromTo is null or empty");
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
            Title = "FilterByTitleAndDate 2", Description = "Test Description 2", StartAt = startAt1, EndAt = endAt2,
        };
        var eventDto3 = new EventRequestDto()
        {
            Title = "FilterByTitleAndDate 3", Description = "Test Description 3", StartAt = startAt2, EndAt = endAt2,
        };

        // Act
        service.CreateEvent(eventDto1);
        service.CreateEvent(eventDto2);
        service.CreateEvent(eventDto3);

        var resultFrom = service.GetEvents(1, 10, fromDate: startAt1);
        var resultTo = service.GetEvents(1, 10, toDate: endAt2);
        var resultFromTo = service.GetEvents(1, 10, fromDate: startAt1, toDate: endAt2);

        // Assert
        // TODO: Change test after remove static from service
        Assert.True(resultFrom != null && resultFrom.Count == 2, $"resultFrom is null or empty");
        Assert.True(resultTo != null && resultTo.Count == 2, $"resultTo is null or empty");
        Assert.True(resultFromTo != null && resultFromTo.Count == 1, $"resultFromTo is null or empty");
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
    //
    // [Fact]
    // public void Test1()
    // {
    // }
}