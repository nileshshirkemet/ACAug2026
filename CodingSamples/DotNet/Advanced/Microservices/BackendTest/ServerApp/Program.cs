using ServerApp.Services;
using Shopping;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc(); //enable gRPC
builder.Services.AddTransient<CustomerModel>();
var app = builder.Build();
app.MapGrpcService<OrderManagerService>();
app.Run();
