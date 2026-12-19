using DemoApp.Data.Shopping;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ShopDbContext>(
    options => options.UseSqlServer("Data Source=iitdac.met.edu;Database=appdb;User Id=dac;Password=metiit;Encrypt=False")
);
builder.Services.AddRazorPages();
builder.Services.AddAuthentication() //enable cookies authentication
    .AddCookie(options => options.LoginPath = "/Index");
var app = builder.Build();
app.MapRazorPages();
app.Run();
