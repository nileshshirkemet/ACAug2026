
using System.Net;
using System.Net.Sockets;

var store = File.ReadAllLines("catalog.txt")
    .Select(line => line.Split('='))
    .ToDictionary(part => part[0], part => part[1]);
Console.WriteLine("Starting server on TCP port 4030...");
//Step 1
var listener = new Socket(SocketType.Stream, ProtocolType.Tcp);
listener.Bind(new IPEndPoint(0, 4030)); //1a
listener.Listen(); //1b
while(true)
{
    //Step 2
    var connection = listener.Accept();
    //Step 3
    new Thread(() => OnConnect(connection)).Start();
}

void OnConnect(Socket client)
{
    try
    {
        //3a
        var remote = new NetworkStream(client);
        using var reader = new StreamReader(remote);
        using var writer = new StreamWriter(remote);
        //3b
        writer.WriteLine("Welcome to MET-OFFICE supplies.");
        writer.Flush(); //push data into the remote stream
        string name = reader.ReadLine();
        if(store.TryGetValue(name, out string info))
        {
            writer.WriteLine(info);
            writer.Flush();
        }

    }
    catch(Exception ex)
    {
        Console.WriteLine("Communication failure: {0}", ex.Message);
    }
    //3c
    client.Close();
}
