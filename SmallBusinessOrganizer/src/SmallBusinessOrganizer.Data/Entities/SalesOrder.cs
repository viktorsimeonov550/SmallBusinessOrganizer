namespace SmallBusinessOrganizer.Data.Entities;

public class SalesOrder : BaseEntity
{
    public string Number { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public SalesOrderStatus Status { get; set; } = SalesOrderStatus.New;
    public string ShippingCity { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    public ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();

    public decimal Total => Items.Sum(i => i.Quantity * i.UnitPrice);
}
