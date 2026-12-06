using EventManager.Models.Event;
using EventManager.Services.Events;

namespace Tests.EventServiceTests;

// Напишите тесты для сервиса EventService, покрывающие:
// Успешные сценарии:
// ------ создание события;
// ------ получение всех событий;
// ------ получение события по ID;
// ------ обновление существующего события;
// удаление существующего события;
// ------ фильтрация по названию;
// ------ фильтрация по датам (startDate, endDate);
// ------ пагинация событий;
// ------ комбинированная фильтрация.
//     Неуспешные сценарии:
// ------ попытка получить событие с несуществующим ID;
// попытка обновить событие с несуществующим ID;
// ------ создание события с некорректными данными (если валидация в сервисе);
// обновление события с некорректными датами (EndAt раньше StartAt).

// Более краткий вариант: MethodName_Scenario_Outcome. Пример: Add_TwoNumbers_ReturnsSum.

// обновление события с некорректными датами (EndAt раньше StartAt). - невозможно проверить так как валидация модели производится средствами .Net
public class UpdateEventTests
{
    [Fact]
    public void UpdateEvent_CreateAndUpdate_EventUpdated()
    {
        // Arrange
        var service = new EventService();

        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto = new EventRequestDto()
        {
            Title = "UpdateEvent", Description = "Test Description", StartAt = startAt, EndAt = endAt,
        };

        var updatedTitle = "UpdateEvent Updated";
        var updatedDescription = "Test Description Updated";
        var startAtUpdated = new DateTime(2028, 12, 2);
        var endAtUpdated = new DateTime(2028, 12, 3);
        var updatedEventDto = new EventRequestDto()
        {
            Title = updatedTitle, Description = updatedDescription, StartAt = startAtUpdated, EndAt = endAtUpdated,
        };
        var updatedModel = new Event(updatedTitle, updatedDescription, startAtUpdated, endAtUpdated);

        // Act
        var created = service.CreateEvent(eventDto);

        var result = service.UpdateEvent(created.Id, updatedEventDto);

        // Assert
        // TODO: Change test after remove static from service
        Assert.Equal(result, updatedModel);

        // Cleanup
        // TODO: Change test after remove static from service
        service.DeleteEvent(created.Id);
    }

    [Fact]
    public void UpdateEventWithIncorectId_CreateAndUpdate_EventNotUpdated()
    {
        // Arrange
        var service = new EventService();

        var title = "UpdateEvent";
        var description = "Test Description";
        var startAt = new DateTime(2026, 12, 2);
        var endAt = new DateTime(2026, 12, 3);
        var eventDto = new EventRequestDto()
        {
            Title = title, Description = description, StartAt = startAt, EndAt = endAt,
        };
        var eventModel = new Event(title, description, startAt, endAt);

        var updatedTitle = "UpdateEvent Updated";
        var updatedDescription = "Test Description Updated";
        var startAtUpdated = new DateTime(2028, 12, 2);
        var endAtUpdated = new DateTime(2028, 12, 3);
        var updatedEventDto = new EventRequestDto()
        {
            Title = updatedTitle, Description = updatedDescription, StartAt = startAtUpdated, EndAt = endAtUpdated,
        };

        // Act
        var created = service.CreateEvent(eventDto);

        var result = service.UpdateEvent(-10, updatedEventDto);

        // Assert
        // TODO: Change test after remove static from service
        Assert.Equal(result, eventModel);

        // Cleanup
        // TODO: Change test after remove static from service
        service.DeleteEvent(created.Id);
    }
}