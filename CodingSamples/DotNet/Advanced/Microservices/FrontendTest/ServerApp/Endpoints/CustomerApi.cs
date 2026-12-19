using System.Security.Claims;
using Grpc.Core;
using Grpc.Core.Utils;
using Microsoft.AspNetCore.Authorization;
using Sales;
using ServerApp.Endpoints.Resources;

namespace ServerApp.Endpoints;

public class CustomerApi
{
    public static async Task<IResult> ReadOrders(string id, OrderManager.OrderManagerClient proxy)
    {
        var request = new CustomerInput { CustomerCode = id };
        using var reply = proxy.FetchOrders(request);
        var resources = from message in await reply.ResponseStream.ToListAsync()
            select new OrderInfo(
                ProductNo: message.ItemCode,
                Quantity: message.ItemCount,
                OrderDate: message.ConfirmationDate
            );
        if(resources.Any())
            return Results.Ok(resources);
        return Results.NotFound();
    }

    [Authorize]
    public static async Task<IResult> CreateOrder(OrderEntry resource, OrderManager.OrderManagerClient proxy, ClaimsPrincipal partner)
    {
        var request = new OrderInput
        {
            CustomerCode = resource.CustomerId,
            ItemCode = resource.ProductNo,
            ItemCount = resource.Quantity
        };
        try
        {
            var reply = await proxy.PlaceOrderAsync(request);
            resource.OrderNo = reply.ConfirmationCode;
            Console.WriteLine($"Order {resource.OrderNo} placed by {partner.Identity.Name}");
            return Results.Ok(resource);
        }
        catch(RpcException ex)
        {
            return Results.Problem(ex.Status.Detail, "CreateOrder", 500);
        }
    }
}
