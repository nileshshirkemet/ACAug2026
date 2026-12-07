
using System.Net.Sockets;

//Step 1
var client = new Socket(SocketType.Stream, ProtocolType.Tcp);
//Step 2
client.Connect(args[1], 4030);
//Step 3a
var remote = new NetworkStream(client);
using var reader = new StreamReader(remote);
using var writer = new StreamWriter(remote);
//Step 3b
Console.WriteLine(reader.ReadLine());
writer.WriteLine(args[0]);
writer.Flush();
string info = reader.ReadLine();
if(info != null)
    Console.WriteLine(info);
else
    Console.WriteLine("Not available!");
//Step 3c
client.Close();
