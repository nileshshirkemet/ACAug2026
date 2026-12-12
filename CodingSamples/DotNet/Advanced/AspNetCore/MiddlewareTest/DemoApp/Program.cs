using DemoApp.Endpoints;
using DemoApp.Middlewares;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(); //enable session with default options
var app = builder.Build();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseMiddleware<Pausing>();
app.MapGet("/Home", Greeting.Welcome);
app.MapMethods("/Login", ["GET", "POST"], Greeting.Hello);
app.Run();
