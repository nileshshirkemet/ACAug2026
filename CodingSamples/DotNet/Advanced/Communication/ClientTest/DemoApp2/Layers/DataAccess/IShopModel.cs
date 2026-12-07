namespace DemoApp.Layers.DataAccess;

public interface IShopModel
{
    //a method can return multiple values, actual return-type
    //of such a method is System.ValueTuple<T1, T2, ..>
    (double, int) FindItem(string name);
}