using System.Text.Json;

namespace DemoApp.Layers.Persistence;

public class RetailStore : IInventory
{
    private List<ItemInfo> items;

    public RetailStore()
    {
        using var doc = new FileStream("catalogs/primary.json", FileMode.Open);
        //Deserialization: reconstructing an object from a stream of bytes
        //into which it was serialized (see AddNewItem)
        items = JsonSerializer.Deserialize<List<ItemInfo>>(doc);
    }

    public ItemInfo FetchItem(string name)
    {
        return items.FirstOrDefault(e => e.Id == name);
    }

    public void AddNewItem(ItemInfo info)
    {
        items.Add(info);
        using var doc = new FileStream("catalogs/primary.json", FileMode.Create);
        //Serialization - mechanism of converting an object into
        //a stream (series) of bytes from which it can be reconstructed 
        JsonSerializer.Serialize(doc, items);
    }
}