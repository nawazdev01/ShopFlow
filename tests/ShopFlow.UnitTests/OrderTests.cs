using ShopFlow.Domain.Entities;

namespace ShopFlow.UnitTests;

public class OrderTests
{
    [Fact]
    public void Total_IsSumOfItemLines()
    {
        var order = new Order(customerId: 1);
        order.AddItem(productId: 1, quantity: 2, unitPrice: 5m);   // 10
        order.AddItem(productId: 2, quantity: 1, unitPrice: 7m);   // 7

        Assert.Equal(17m, order.Total);
    }

    [Fact]
    public void MarkPaid_WhenNoItems_Throws()
    {
        var order = new Order(customerId: 1);

        Assert.Throws<InvalidOperationException>(() => order.MarkPaid());
    }

    [Fact]
    public void Ship_WhenOrderNotPaid_Throws()
    {
        var order = new Order(customerId: 1);
        order.AddItem(1, 1, 5m);

        Assert.Throws<InvalidOperationException>(() => order.Ship());
    }

    [Fact]
    public void Ship_WhenOrderPaid_SetsStatusShipped()
    {
        var order = new Order(customerId: 1);
        order.AddItem(1, 1, 5m);
        order.MarkPaid();

        order.Ship();

        Assert.Equal(OrderStatus.Shipped, order.Status);
    }
}