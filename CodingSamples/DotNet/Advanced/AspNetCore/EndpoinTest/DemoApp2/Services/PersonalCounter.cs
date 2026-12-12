namespace DemoApp.Services;

public class PersonalCounter(int step) : ISimpleCounter
{
    private readonly Dictionary<string, long> store = [];

    private readonly Lock guard = new();

    public long CountNext(string id)
    {
        using(guard.EnterScope())
        {
            store.TryGetValue(id, out long current);
            store[id] = current += step;
            return current;
        }
    }
}