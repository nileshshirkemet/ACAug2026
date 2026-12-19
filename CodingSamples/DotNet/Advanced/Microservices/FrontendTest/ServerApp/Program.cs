using System.Security.Claims;
using Sales;
using ServerApp.Endpoints;
using ServerApp.Security;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication()
    .AddJwtBearer(options => options.TokenValidationParameters = JwtHelper.CreateValidator());
builder.Services.AddAuthorization();
builder.Services.AddGrpcClient<OrderManager.OrderManagerClient>(
    channel => channel.Address = new Uri("http://localhost:4040")
);
//web-browser only allows client-side code originating from an endpoint
//to consume resources shared by that same endpoint (same-origin policy)
//or from another endpoint that supports CORS (cross-origin resource sharing)
//headers
builder.Services.AddCors(); //enable CORS
var app = builder.Build();
app.UseCors();
app.UseAuthorization();
var sales = app.MapGroup("/api");
sales.MapGet("/partner/{id}", PartnerApi.SendPasscode);
sales.MapPost("/partner", PartnerApi.SendToken);
sales.MapGet("/partner", (ClaimsPrincipal user) => new
{
    Text = $"Hello {user.Identity.Name}",
    Time = DateTime.Now.ToString()
}).RequireAuthorization();
sales.MapGet("/customer/{id}", CustomerApi.ReadOrders).RequireAuthorization();
sales.MapPost("/customer", CustomerApi.CreateOrder);
sales.RequireCors(policy => policy
    .WithOrigins("http://localhost:5001")
    .AllowAnyMethod()
    .AllowAnyHeader()
);
app.Run();
