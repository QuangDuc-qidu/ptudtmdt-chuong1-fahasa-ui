namespace KhungHinh.Models;

public sealed class Order
{
    public int ID { get; set; }
    public Guid CheckoutKey { get; set; }
    public string OrderCode { get; set; } = "";
    public DateTimeOffset PlacedAt { get; set; }
    public ShippingDetail Shipping { get; set; } = new();
    public decimal Total { get; set; }
    public ICollection<OrderItem> Items { get; } = new List<OrderItem>();
}

public sealed class OrderItem
{
    public int ID { get; set; }
    public int OrderID { get; set; }
    public int MovieID { get; set; }
    public string MovieTitle { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed class ShippingDetail
{
    public int OrderID { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
}