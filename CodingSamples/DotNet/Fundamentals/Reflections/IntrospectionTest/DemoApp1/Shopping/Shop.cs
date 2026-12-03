namespace DemoApp.Shopping;

public class Shop
{
    //expression bodied read-only property
    public static Item PopularItem => new ("cpu", "intel");

    public static Customer BestCustomer => new ("Jack", 100000, 5);

}