using System.ComponentModel;

namespace ShopFlow.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = new();

    public int          Id          { get; private set; }
    public int          CustomerId  { get; private set; }
    public OrderStatus  Status      { get; private set; } = OrderStatus.Pending;
    public DateTime     CreatedAt   { get; private set; }

    public IReadOnlyList<OrderItem> Items => _items;

    public decimal Total => _items.Sum(i => i.LineTotal);

    private Order(){}
    
    public Order(int customerId)
    {
        CustomerId = customerId;
        CreatedAt = DateTime.UtcNow;
    }
    
    public void AddItem(int productId, int quantity, decimal unitPrice)
    {
        if(Status != OrderStatus.Pending)
            throw new InvalidOperationException("Can only change a pending order");
        _items.Add(new OrderItem(productId,quantity,unitPrice));
    }

    public void MarkPaid()
    {
        if(_items.Count == 0)
            throw new InvalidOperationException("An Order must have atleast one item");
        if(Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only a pending order Can be paid");
        Status = OrderStatus.Paid;
    }

    public void Ship()
    {
        if(Status != OrderStatus.Paid)
            throw new InvalidOperationException("Only Paid order can be shipped");
        Status = OrderStatus.Shipped;
    }

    public void Cancel()
    {
        if(Status == OrderStatus.Shipped)
            throw new InvalidOperationException("Cannot Cancel already shipped order");
        if(Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Order is alreadt Cancelled");
        Status = OrderStatus.Cancelled;
    }


}