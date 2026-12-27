namespace EventManager.Models.Event;

/// <summary>
/// Класс содержит информацию об одной странице событий.
/// </summary>
public class EventsPage
{
    /// <summary>
    /// Общее количество событий, доступных в источнике данных.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Список событий данной страницы.
    /// </summary>
    public List<Event> Events { get; set; } = new List<Event>();

    /// <summary>
    /// Номер текущий страницы.
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// Количество элементов на одной странице.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// метод преобразования модели в DTO
    /// </summary>
    /// <returns>Заполненый DTO объект</returns>
    public EventsPageResultDto ToDto()
    {
        return new EventsPageResultDto
        {
            Total = Total,
            Events = Events.Select(e => e.ToDto()).ToList(),
            Page = Page,
            PageSize = PageSize
        };
    }
}

