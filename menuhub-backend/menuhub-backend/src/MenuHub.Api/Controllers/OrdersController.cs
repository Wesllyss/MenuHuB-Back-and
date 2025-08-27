using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MenuHub.Api.Contracts;
using MenuHub.Api.Data;
using MenuHub.Api.Domain;
using MenuHub.Api.Realtime;
using Microsoft.AspNetCore.SignalR;
using MenuHub.Api.Services;

namespace MenuHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(AppDbContext db, IMapper mapper, IHubContext<OrdersHub> hub, PaymentService paymentSvc) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest req)
    {
        var table = await db.Tables.Include(t => t.Restaurant).FirstOrDefaultAsync(t => t.Id == req.TableId);
        if (table == null) return NotFound("Table not found");

        var order = new Order { TableId = table.Id, Status = OrderStatus.Opened };
        foreach (var it in req.Items)
        {
            var menuItem = await db.MenuItems.FindAsync(it.MenuItemId);
            if (menuItem == null) return BadRequest($"Menu item {it.MenuItemId} not found");
            order.Items.Add(new OrderItem {
                MenuItemId = menuItem.Id,
                Qty = it.Qty,
                UnitPrice = menuItem.Price,
                Note = it.Note
            });
        }
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Qty);
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        await hub.Clients.Group($"restaurant:{table.RestaurantId}")
            .SendAsync(HubEvents.OrderCreated, new { order.Id, table.RestaurantId, order.Total, order.CreatedAt });

        var dto = await db.Orders
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .Where(o => o.Id == order.Id)
            .Select(o => new OrderDto(
                o.Id, o.TableId, o.Status, o.CreatedAt, o.Total,
                o.Items.Select(i => new OrderItemDto(i.Id, i.MenuItemId, i.MenuItem!.Name, i.Qty, i.UnitPrice, i.Note)).ToList()
            )).FirstAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, dto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var order = await db.Orders
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        var dto = new OrderDto(order.Id, order.TableId, order.Status, order.CreatedAt, order.Total,
            order.Items.Select(i => new OrderItemDto(i.Id, i.MenuItemId, i.MenuItem!.Name, i.Qty, i.UnitPrice, i.Note)).ToList());
        return dto;
    }

    [HttpPost("{id:int}/items")]
    public async Task<ActionResult> AddItem(int id, [FromBody] AddOrderItemRequest req)
    {
        var order = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null || order.Status != OrderStatus.Opened) return BadRequest("Invalid order");
        var menuItem = await db.MenuItems.FindAsync(req.MenuItemId);
        if (menuItem == null) return BadRequest("Menu item not found");
        order.Items.Add(new OrderItem { MenuItemId = menuItem.Id, Qty = req.Qty, UnitPrice = menuItem.Price, Note = req.Note });
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Qty);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{orderId:int}/items/{itemId:int}")]
    public async Task<ActionResult> RemoveItem(int orderId, int itemId)
    {
        var order = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null) return NotFound();
        var item = order.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return NotFound();
        order.Items.Remove(item);
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Qty);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/pay")]
    public async Task<ActionResult> Pay(int id, [FromBody] PayOrderRequest req)
    {
        var order = await db.Orders.Include(o => o.Table).ThenInclude(t => t!.Restaurant).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        if (order.Status != OrderStatus.Opened) return BadRequest("Order not open");

        var payment = new Payment { OrderId = order.Id, Method = req.Method, Amount = req.Amount };
        db.Payments.Add(payment);
        await db.SaveChangesAsync();

        var status = await paymentSvc.ProcessAsync(req.Method, req.Amount, order.Total);
        payment.Status = status;
        if (status == PaymentStatus.Approved)
        {
            order.Status = OrderStatus.Paid;
            await hub.Clients.Group($"restaurant:{order.Table!.RestaurantId}")
                .SendAsync(HubEvents.OrderStatusChanged, new { order.Id, order.Status });
        }
        await db.SaveChangesAsync();
        return Ok(new { payment.Id, payment.Status });
    }
}
