using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ShopFlow.Infrastructure.Persistence;

public class ShopFlowDbContextFactory : IDesignTimeDbContextFactory<ShopFlowDbContext>
{
    public ShopFlowDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ShopFlowDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=shopflow;Username=shop;Password=shop_pw")
            .Options;

        return new ShopFlowDbContext(options);
    }
}