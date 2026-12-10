namespace EventManager.Models.Event;

/// <summary>
/// Класс содержит информацию об одной странице событий.
/// </summary>
public class EventsPageResultDto
{
    /// <summary>
    /// Общее количество событий, доступных в источнике данных.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Список событий данной страницы.
    /// </summary>
    public List<EventResponseDto> Events { get; set; } = new();

    /// <summary>
    /// Номер текущий страницы.
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// Количество элементов на одной странице.
    /// </summary>
    public int PageSize { get; set; }
}
