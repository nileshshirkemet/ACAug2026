using DemoApp.Models;
using DemoApp.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(); //enable full MVC
builder.Services.AddSingleton<ISimpleCounter, PersonalCounter>();
builder.Services.AddTransient<SiteModel>();
var app = builder.Build();
//map path /X/Y to action method Y of Controller derived 
//XController class using X=Home and Y=Index as default
app.MapDefaultControllerRoute();
app.Run();
