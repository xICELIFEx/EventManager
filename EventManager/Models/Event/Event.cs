namespace EventManager.Models.Event;

/// <summary>
/// Модель описывающая событие
/// </summary>
public class Event : IEquatable<Event>
{
    private static int _nextId = 1;

    /// <summary>
    /// Id события
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Название события
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Описание события
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Начало события
    /// </summary>
    public DateTime StartAt { get; set; }

    /// <summary>
    /// Конец события
    /// </summary>
    public DateTime EndAt { get; set; }

    /// <summary>
    /// Базовый конструктор события
    /// </summary>
    /// <param name="title">Название события</param>
    /// <param name="description">Описание события</param>
    /// <param name="startAt">Начало события</param>
    /// <param name="endAt">Конец события</param>
    public Event(string title, string description, DateTime startAt, DateTime endAt)
        : this(_nextId++, title, description, startAt, endAt)
    {
    }

    /// <summary>
    /// Конструктор копирования
    /// </summary>
    /// <param name="sourceEvent">источник данных</param>
    public Event(Event sourceEvent)
        : this(sourceEvent.Id, sourceEvent.Title, sourceEvent.Description, sourceEvent.StartAt, sourceEvent.EndAt)
    {
    }

    private Event(int id, string title, string description, DateTime startAt, DateTime endAt)
    {
        Id = id;
        Title = title;
        Description = description;
        StartAt = startAt;
        EndAt = endAt;
    }

    /// <summary>
    /// метод преобразования модели в DTO
    /// </summary>
    /// <returns>Заполненый DTO объект</returns>
    public EventResponseDto ToDto()
    {
        return new EventResponseDto
        {
            Id = Id,
            Title = Title,
            Description = Description,
            StartAt = StartAt,
            EndAt = EndAt,
        };
    }

    public static bool operator ==(Event? left, Event? right) =>
        Equals(left, right);

    public static bool operator !=(Event? left, Event? right) =>
        !Equals(left, right);

    public override bool Equals(object? obj) => Equals(obj as Event);

    public bool Equals(Event? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Title.Equals(other.Title) &&
               Description.Equals(other.Description) &&
               StartAt.Equals(other.StartAt) &&
               EndAt.Equals(other.EndAt);
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }
}