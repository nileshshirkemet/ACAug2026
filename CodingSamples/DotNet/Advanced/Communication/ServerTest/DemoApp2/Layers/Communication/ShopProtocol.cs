using DemoApp.Layers.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace DemoApp.Layers.Communication;

public class ShopProtocol(IInventory storeroom, [FromKeyedServices("bulk")] IInventory warehouse)
{
    public async Task ExchangeAsync(StreamReader reader, StreamWriter writer)
    {
        await writer.WriteLineAsync("Welcome to MET-DIGITAL supplies.");
        string name = await reader.ReadLineAsync();
        var info = storeroom.FetchItem(name) ?? warehouse.FetchItem(name);
        if(info != null)
            await writer.WriteLineAsync($"COST is {info.Cost} with STOCK of {info.Stock}");
    }
}