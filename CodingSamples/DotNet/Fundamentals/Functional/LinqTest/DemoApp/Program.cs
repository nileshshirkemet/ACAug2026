using DemoApp.Shopping;

switch (args[0])
{
    case "items":
        var items = Shop.FetchItems()
            .Where(i => i.Brand == args[1])
            .Select(i => i.Name);
        foreach(var entry in items)
            Console.WriteLine(entry);
        break;
    case "customers":
        decimal min = decimal.Parse(args[1]);
        var customers = from c in Shop.FetchCustomers()
            where c.Purchase >= min
            orderby c.Id.Length descending
            select new { Name = c.Id, Feedback = c.Stars() };
        foreach(var entry in customers)
            Console.WriteLine("{0, -16}{1, 6}", entry.Name, entry.Feedback);
        break;
    case "suppliers":
        int total = Shop.FetchSuppliers()
            .Where(s => s.Item == args[1])
            .Sum(s => s.Quantity);
        Console.WriteLine("Total supply for {0} is {1}.", args[1], total);
        break;

}

