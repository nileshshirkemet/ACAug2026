using System.Reflection;
using DemoApp.Shopping;

class Program
{
    static void Present(object info)
    {
        Type t = info.GetType();
        Console.WriteLine("<{0}>", t.Name);
        foreach(PropertyInfo pi in t.GetProperties())
        {
            Console.WriteLine("  <{0}>{1}</{0}>", pi.Name, pi.GetValue(info));
        }
        Console.WriteLine("</{0}>", t.Name);
        Console.WriteLine();
    }

    static void Main()
    {
        Present(Shop.PopularItem);
        Present(Shop.BestCustomer);
    }
}
