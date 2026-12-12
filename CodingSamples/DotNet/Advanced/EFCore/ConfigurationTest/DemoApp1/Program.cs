using DemoApp.Shopping;

using var shop = new ShopDbContext();
if(args.Length < 3)
{
    var selection = from c in shop.Customers
        where c.Id == args[0]
        select new
        {
            Balance = c.Credit,
            Invoice = c.Orders //automatic loading of child entities
        };
    var customer = selection.First();
    Console.WriteLine("Balance: {0:0.00}", customer.Balance);
    Console.WriteLine("Invoice");
    foreach(var entry in customer.Invoice)
    {
        Console.WriteLine("{0, -6}{1, 8}{2, 16}", entry.ProductId, entry.Quantity, entry.OrderDate);
    }
}
else
{
    var ctr = shop.Counters.Find("order");
    var order = new Order
    {
        Id = ++ctr.CurrentValue + ctr.SeedValue,
        OrderDate = DateOnly.FromDateTime(DateTime.Now),
        CustomerId = args[0].ToUpper(),
        ProductId = int.Parse(args[1]),
        Quantity = int.Parse(args[2])
    };
    shop.Orders.Add(order);
    try
    {
        shop.SaveChanges();
        Console.WriteLine("New Order Number: {0}", order.Id);
    }
    catch(Exception ex)
    {
        Console.WriteLine("Order Failed: {0}", ex.InnerException.Message);
    }

}
