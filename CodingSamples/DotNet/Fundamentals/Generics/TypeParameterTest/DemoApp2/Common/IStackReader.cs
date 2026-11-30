namespace DemoApp.Common;

//a generuc interface covariant over type-parameter T
public interface IStackReader<out T>
{
    T Pop();
    bool Empty();
}