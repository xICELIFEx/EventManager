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
        : this(Interlocked.Increment(ref _nextId), title, description, startAt, endAt)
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

    /// <summary>
    /// Переопределение оператора сравнения
    /// </summary>
    /// <param name="left">событие для проверки</param>
    /// <param name="right">событие для проверки</param>
    /// <returns>Возвращает true, если left и right равны; в противном случае возвращает false.</returns>
    public static bool operator ==(Event? left, Event? right) =>
        Equals(left, right);

    /// <summary>
    /// Переопределение оператора «не равно»
    /// </summary>
    /// <param name="left">событие для проверки</param>
    /// <param name="right">событие для проверки</param>
    /// <returns>Возвращает true, если left и right не равны; в противном случае возвращает false.</returns>
    public static bool operator !=(Event? left, Event? right) =>
        !Equals(left, right);

    /// <summary>
    /// Сравнивает текущий экземпляр с другим экземпляром события
    /// </summary>
    /// <param name="obj">событие для проверки</param>
    /// <returns>Возвращает значение true, если текущий экземпляр равен другому экземпляру; в противном случае — false.</returns>
    public override bool Equals(object? obj) => Equals(obj as Event);

    /// <summary>
    /// Сравнивает текущий экземпляр с другим экземпляром события
    /// </summary>
    /// <param name="other">событие для проверки</param>
    /// <returns>Возвращает значение true, если текущий экземпляр равен другому экземпляру; в противном случае — false.</returns>
    public bool Equals(Event? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id.Equals(other.Id) &&
               Title.Equals(other.Title) &&
               Description.Equals(other.Description) &&
               StartAt.Equals(other.StartAt) &&
               EndAt.Equals(other.EndAt);
    }

    /// <summary>
    /// Сравнивает текущий экземпляр с другим экземпляром события по значениям полей данных
    /// </summary>
    /// <param name="other">событие для проверки</param>
    /// <returns>Возвращает значение true, если текущий экземпляр равен другому экземпляру; в противном случае — false.</returns>
    public bool EqualsByFields(Event? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Title.Equals(other.Title) &&
               Description.Equals(other.Description) &&
               StartAt.Equals(other.StartAt) &&
               EndAt.Equals(other.EndAt);
    }

    /// <summary>
    /// Used to obtain the hash code of an event object
    /// </summary>
    /// <returns>Hash code of an object</returns>
    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}