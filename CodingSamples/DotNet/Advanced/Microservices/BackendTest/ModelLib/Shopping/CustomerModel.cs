using Microsoft.EntityFrameworkCore;
using Shopping.Entities;

namespace Shopping;

public class CustomerModel
{
    public async Task<List<Order>> LoadOrdersAsync(string customerId)
    {
        using var shop = new ShopDbContext();
        return await shop.Orders
            .Where(e => e.CustomerId == customerId)
            .ToListAsync();
    }

    public async Task<Order> SaveOrderAsync(string customerId, int productNo, int quantity)
    {
        using var shop = new ShopDbContext();
        var ctr = await shop.Counters.FindAsync("order");
        var order = new Order
        {
            Id = ctr.NextId,
            OrderDate = DateOnly.FromDateTime(DateTime.Now),
            CustomerId = customerId,
            ProductNo = productNo,
            Quantity = quantity
        };
        shop.Orders.Add(order);
        await shop.SaveChangesAsync();
        return order;
    }
}