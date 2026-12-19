using DemoApp.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(); //enable razor-pages
builder.Services.AddScoped<ISimpleCounter, UniversalCounter>();
var app = builder.Build();
//for each ~/Pages/X.cshtml map razor-page handler to path /X
//or an alternative path specified by its @page directive
//using X=Index by default
app.MapRazorPages();
app.Run();
