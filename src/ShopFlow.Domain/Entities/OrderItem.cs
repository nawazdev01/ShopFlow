namespace ShopFlow.Domain.Entities;
public class OrderItem
{
    public int      Id          { get; private set; }
    public int      ProductId   { get; private set; }
    public int      Quantity    { get; private set; }
    public decimal  UnitPrice   { get; private set; }
    
    public decimal LineTotal => Quantity * UnitPrice;
    
    private OrderItem() {}

    public OrderItem(int productId, int quantity, decimal unitPrice)
    {
        if(quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero");
        if(unitPrice <= 0)
            throw new ArgumentException("Price must be greater than zero");

        ProductId = productId;
        Quantity  = quantity;
        UnitPrice = unitPrice;
           
    }
}