using DemoApp.Layers.Communication;
using DemoApp.Layers.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<ShopWorker>();
builder.Services.AddTransient<ShopProtocol>();
builder.Services.AddSingleton<IInventory, RetailStore>();
builder.Services.AddKeyedTransient<IInventory, WholesaleStore>("bulk");
var app = builder.Build();
app.Run();
