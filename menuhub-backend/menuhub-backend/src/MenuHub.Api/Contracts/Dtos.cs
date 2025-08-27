using MenuHub.Api.Domain;

namespace MenuHub.Api.Contracts;

public record MenuItemDto(int Id, string Name, string? Description, decimal Price, bool IsActive);
public record MenuCategoryDto(int Id, string Name, int DisplayOrder, List<MenuItemDto> Items);
public record MenuResponse(int RestaurantId, string RestaurantName, List<MenuCategoryDto> Categories);

public record CreateOrderItemRequest(int MenuItemId, int Qty, string? Note);
public record CreateOrderRequest(int TableId, List<CreateOrderItemRequest> Items);
public record OrderItemDto(int Id, int MenuItemId, string Name, int Qty, decimal UnitPrice, string? Note);
public record OrderDto(int Id, int TableId, OrderStatus Status, DateTime CreatedAt, decimal Total, List<OrderItemDto> Items);

public record AddOrderItemRequest(int MenuItemId, int Qty, string? Note);
public record PayOrderRequest(PaymentMethod Method, decimal Amount);
