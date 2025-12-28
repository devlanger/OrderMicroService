public class OutboxEvent
{
    public int Id { get; set; }
    public string EventType { get; set; } = default!;
    public string Payload { get; set; } = default!;
    public bool Sent { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class EventTypes
{
    public const string OrderCreated = "OrderCreated";
    public const string OrderUpdated = "OrderCreated";
    public const string OrderDelete = "OrderCreated";
}