namespace ShopFlow.Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public int Version { get; set; }

    private Product() {}

    public Product(string name, decimal price, int stockQuantity)
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required");
        if(price <= 0)
            throw new ArgumentException("Price should be greater than zero");
        if(stockQuantity < 0)
            throw new ArgumentException("Stock cannot be negative");
        
        Name = name;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public void Reserve(int quantity)
    {
        if(quantity <= 0)
            throw new ArgumentException("Quantity should not be zero");
        if(quantity > StockQuantity)
            throw new InvalidOperationException($"Only {StockQuantity} in stock");
        StockQuantity -= quantity;
        Version++;
    }

    public void Restock(int quantity)
    {
        if(quantity <= 0)
            throw new ArgumentException("Quantity should not be zero");
        
        StockQuantity += quantity;
        Version++;
    }
}
