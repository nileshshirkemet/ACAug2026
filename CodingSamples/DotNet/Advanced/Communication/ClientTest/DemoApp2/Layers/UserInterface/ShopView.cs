using DemoApp.Layers.DataAccess;

namespace DemoApp.Layers.UserInterface;

public class ShopView(IShopModel shop)
{
    public void Render()
    {
        Console.Clear();
        Console.WriteLine("Welcome Customer.");
        Console.Write("Item    : ");
        string name = Console.ReadLine().ToLower();
        Console.Write("Quantity: ");
        int quantity = int.Parse(Console.ReadLine());
        (double cost, int stock) = shop.FindItem(name);
        if(quantity <= stock)
            Console.WriteLine("Total Payment: {0:0.00}", 1.08 * quantity * cost);
        else
            Console.WriteLine("Not available!");
    }   
}