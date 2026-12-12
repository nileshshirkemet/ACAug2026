using Sales.Entities;

namespace Sales;

public class Report
{
    public static void PrintProducts(IEnumerable<Product> store)
    {
        Console.WriteLine("All Products");
        foreach(var product in store)
            Console.WriteLine("{0, -6}{1, 12:0.00}{2, 8}", product.Id, product.Price, product.Stock);
    }

    public static void PrintOrders(Product product)
    {
        Console.WriteLine("Orders for product {0}", product.Id);
        foreach(var order in product.Orders)
            Console.WriteLine("{0, -6}{1, 12:yyyy-MM-dd}{2, 8}", order.CustomerId, order.OrderDate, order.Quantity);
    }
}
