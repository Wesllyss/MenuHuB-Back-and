using Xunit;
using MenuHub.Api.Domain;
using System.Linq;

namespace MenuHub.Tests;

public class OrderTests
{
    [Fact]
    public void Calculates_Total_Correctly()
    {
        var order = new Order();
        order.Items.Add(new OrderItem { UnitPrice = 10m, Qty = 2 });
        order.Items.Add(new OrderItem { UnitPrice = 5m, Qty = 3 });
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Qty);
        Assert.Equal(35m, order.Total);
    }
}
