using Microsoft.AspNetCore.SignalR;

namespace MenuHub.Api.Realtime;

public class OrdersHub : Hub
{
    public async Task JoinRestaurantGroup(int restaurantId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"restaurant:{restaurantId}");
}
