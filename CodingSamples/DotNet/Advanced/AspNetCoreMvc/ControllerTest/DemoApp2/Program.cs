using DemoApp.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); //enable MVC without views
builder.Services.AddTransient<SiteModel>();
var app = builder.Build();
//includes static-file middleware with support
//for default html files (like index.html)
app.UseFileServer();
app.UseRouting();
//map action methods of controllers using path/verb in their metadata
app.MapControllers();
app.Run();
