using Grpc.Core;
using Grpc.Core.Utils;
using Sales;
using Shopping;

namespace ServerApp.Services;

public class OrderManagerService(CustomerModel model) : OrderManager.OrderManagerBase
{
    public override async Task<OrderStatus> PlaceOrder(OrderInput request, ServerCallContext context)
    {
        try
        {
            var order = await model.SaveOrderAsync(request.CustomerCode, request.ItemCode, request.ItemCount);
            return new OrderStatus { ConfirmationCode = order.Id };
        }
        catch(Exception)
        {
            context.Status = new Status(StatusCode.InvalidArgument, "Order Failed");
            return new OrderStatus();
        }
    }

    public override async Task FetchOrders(CustomerInput request, IServerStreamWriter<CustomerOrder> responseStream, ServerCallContext context)
    {
        var messages = from entity in await model.LoadOrdersAsync(request.CustomerCode)
            select new CustomerOrder
            {
                ItemCode = entity.ProductNo,
                ItemCount = entity.Quantity,
                ConfirmationDate = entity.OrderDateAsString
            };
        await responseStream.WriteAllAsync(messages); 
    }
}