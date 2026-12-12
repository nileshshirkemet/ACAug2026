using DemoApp.Endpoints;
using DemoApp.Services;

var builder = WebApplication.CreateBuilder(args);
if(builder.Configuration.GetValue("Counting:Volatile", true))
{
    //passing factory method to service provider
    builder.Services.AddSingleton<ISimpleCounter>(sp => new PersonalCounter(1));
}
else
{
    //the scoped life-time mode activates an instance of service type and
    //binds it to a specific scope (like request), this same instance is
    //injected into any dependent service that also belongs to same scope,
    //it is suitable for a service with disposable state
    builder.Services.AddScoped<ISimpleCounter, UniversalCounter>();
}
var app = builder.Build();
app.MapGet("/Home", Greeting.Welcome);
app.MapPost("/Login", Greeting.Hello);
app.Run();
