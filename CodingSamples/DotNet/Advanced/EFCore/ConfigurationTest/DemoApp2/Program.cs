using DemoApp.Shopping;
using Microsoft.EntityFrameworkCore;
using Sales;

var db = new DbContextOptionsBuilder<ShopDbContext>();
if(args.Length < 2)
    db.UseSqlServer("Data Source=iitdac.met.edu;Database=appdb;User Id=dac;Password=metiit;Encrypt=False");
else
    db.UseSqlite($"Data Source={args[1]}");

using var shop = new ShopDbContext(db.Options);
int pno = int.Parse(args[0]);
var product = shop.Products.Find(pno); //does not automatically load child entities
if(product is null)
    Report.PrintProducts(shop.Products);
else
{
    //explicit loading of child entities
    shop.Entry(product).Collection(p => p.Orders).Load();
    Report.PrintOrders(product);
}

