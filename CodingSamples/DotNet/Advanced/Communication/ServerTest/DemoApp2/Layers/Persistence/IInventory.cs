namespace DemoApp.Layers.Persistence;

public interface IInventory
{
    ItemInfo FetchItem(string name);

    void AddNewItem(ItemInfo info);
}
