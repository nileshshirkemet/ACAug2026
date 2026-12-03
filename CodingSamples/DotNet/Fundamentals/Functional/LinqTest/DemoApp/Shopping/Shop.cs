using System.Xml.Linq;

namespace DemoApp.Shopping;

public class Shop
{
    public static Item[] FetchItems()
    {
        return [
            new Item("cpu", "intel"),
            new Item("ddr", "samsung"),
            new Item("motherboard", "intel"),
            new Item("cpu", "amd"),
            new Item("mouse", "logitech"),
            new Item("ssd", "samsung"),
            new Item("keyboard", "logitech"),
            new Item("ssd", "seagate"),
            new Item("mouse", "microsoft"),
            new Item("monitor", "samsung"),
            new Item("motherboard", "amd")
        ];
    }

    public static ICollection<Customer> FetchCustomers()
    {
        var customers = new List<Customer>();
        customers.Add(new Customer("Pratik", 65000, 3));
        customers.Add(new Customer("Akash", 48000, 4));
        customers.Add(new Customer("Durgesh", 76000, 4));
        customers.Add(new Customer("Nidhi", 84000, 5));
        customers.Add(new Customer("Gauri", 26000, 2));
        customers.Add(new Customer("Sham", 98000, 5));
        customers.Add(new Customer("Vijay", 52000, 3));
        customers.Add(new Customer("Komal", 38000, 2));
        customers.Add(new Customer("Monish", 66000, 1));
        return customers;
    }

    public static List<Distributor> FetchSuppliers()
    {
        using FileStream doc = new FileStream("suppliers.xml", FileMode.Open);
        var root = XElement.Load(doc);
        return root.Elements("Supplier")
            .Select(s => new Distributor
            {
                Name = (string) s.Attribute("Id"),
                Item = (string) s.Element("Component"),
                Quantity = (int) s.Element("Stock")
            })
            .ToList();
    }
}