using ShopFlow.Domain.Entities;
namespace ShopFlow.UnitTests;
public class ProductTests()
{
    [Fact]
    public void Reserve_WhenEnoughStock_ReducesStockAndBumpsVersion()
    {
        var product = new Product("Chairs",50m,10);
        product.Reserve(3);
        Assert.Equal(7, product.StockQuantity);
        Assert.Equal(1,product.Version);
    }
    [Fact]
    public void Reserve_WhenNotEnoughStock_Throws()
    {
        var product = new Product("Chair",50m,2);
        
        Assert.Throws<InvalidOperationException>(() => product.Reserve(5));
    }
    [Fact]
    public void Constructor_WhenPriceIsZero_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Product("Chair",0m,10));
    }
}