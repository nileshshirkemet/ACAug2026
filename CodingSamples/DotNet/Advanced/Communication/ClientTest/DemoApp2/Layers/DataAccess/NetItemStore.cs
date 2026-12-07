using System.Net.Sockets;

namespace DemoApp.Layers.DataAccess;

public class NetItemStore(string host) : IShopModel
{
    public (double, int) FindItem(string name)
    {
        using var client = new TcpClient(host, 4030);
        using var reader = new StreamReader(client.GetStream());
        using var writer = new StreamWriter(client.GetStream()) { AutoFlush = true };
        reader.ReadLine(); //read and ignore greeting message
        writer.WriteLine(name);
        string info = reader.ReadLine();
        if(info != null)
        {
            string[] segments = info.Split(' ');
            return (
                double.Parse(segments[2]),
                int.Parse(segments[6])
            );
        }
        return default; // (0.0, 0);
    }
}