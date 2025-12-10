using System;

public enum DeliveryStatus
{
    Received,
    Declined,
    Completed,
}

public class DeliveryLog
{
    public int Id { get; set; }
    public string PickupLocation { get; set; }
    public string DeliveryLocation { get; set; }
    public float Price { get; set; }
    public bool IsSuccess { get; set; }
    public DeliveryStatus Status { get; set; }
    public DateTime CreatedTime { get; set; }
    public DateTime? CompletedTime { get; set; }
}
