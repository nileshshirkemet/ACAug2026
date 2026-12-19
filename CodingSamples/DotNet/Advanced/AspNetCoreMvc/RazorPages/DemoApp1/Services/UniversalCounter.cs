namespace DemoApp.Services;

public class UniversalCounter : ISimpleCounter, IDisposable
{
    private long current;

    public UniversalCounter()
    {
        try
        {
            using var reader = new BinaryReader(new FileStream("hits.dat", FileMode.Open));
            current = reader.ReadInt64();
        }
        catch
        {
            current = 0;
        }
    }

    public long CountNext(string id)
    {
        return Interlocked.Increment(ref current);
    }

    public void Dispose()
    {
        using var writer = new BinaryWriter(new FileStream("hits.dat", FileMode.Create));
        writer.Write(current);
    }
}