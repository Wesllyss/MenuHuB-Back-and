using System.ComponentModel.DataAnnotations;

namespace MenuHub.Api.Domain;

public class Restaurant
{
    public int Id { get; set; }
    [MaxLength(120)] public string Name { get; set; } = default!;
    [MaxLength(18)] public string Cnpj { get; set; } = default!;
    [MaxLength(20)] public string Phone { get; set; } = default!;

    public ICollection<MenuCategory> Categories { get; set; } = new List<MenuCategory>();
    public ICollection<Table> Tables { get; set; } = new List<Table>();
}

public class MenuCategory
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    [MaxLength(80)] public string Name { get; set; } = default!;
    public int DisplayOrder { get; set; }

    public Restaurant? Restaurant { get; set; }
    public ICollection<MenuItem> Items { get; set; } = new List<MenuItem>();
}

public class MenuItem
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    [MaxLength(120)] public string Name { get; set; } = default!;
    [MaxLength(500)] public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public MenuCategory? Category { get; set; }
}

public class Table
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    [MaxLength(10)] public string Code { get; set; } = default!;
    public string? QrCodeUrl { get; set; }

    public Restaurant? Restaurant { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public int TableId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Opened;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public decimal Total { get; set; }

    public Table? Table { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int MenuItemId { get; set; }
    public int Qty { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Note { get; set; }

    public Order? Order { get; set; }
    public MenuItem? MenuItem { get; set; }
}

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Order? Order { get; set; }
}
