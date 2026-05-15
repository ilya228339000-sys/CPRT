namespace AutoPartsApp.Services;

public class AppNotification
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsRead { get; set; } = false;
    public string? OrderNumber { get; set; }
    public int? OrderId { get; set; }
}

public class NotificationService
{
    private readonly List<AppNotification> _notifications = [];
    private int _nextId = 1;

    public event Action? NotificationsChanged;

    public IReadOnlyList<AppNotification> All => _notifications.AsReadOnly();
    public int UnreadCount => _notifications.Count(n => !n.IsRead);

    public void Add(string title, string message, string? orderNumber = null, int? orderId = null)
    {
        _notifications.Insert(0, new AppNotification
        {
            Id = _nextId++,
            Title = title,
            Message = message,
            OrderNumber = orderNumber,
            OrderId = orderId
        });
        NotificationsChanged?.Invoke();
    }

    public void MarkRead(int id)
    {
        var n = _notifications.FirstOrDefault(x => x.Id == id);
        if (n != null) { n.IsRead = true; NotificationsChanged?.Invoke(); }
    }

    public void MarkAllRead()
    {
        foreach (var n in _notifications) n.IsRead = true;
        NotificationsChanged?.Invoke();
    }

    public void Remove(int id)
    {
        var n = _notifications.FirstOrDefault(x => x.Id == id);
        if (n != null) { _notifications.Remove(n); NotificationsChanged?.Invoke(); }
    }
}
