using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DemoApp.Layers.Communication;

public class ShopWorker(
    ILogger<ShopWorker> logging,
    IConfiguration config,
    ShopProtocol protocol
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int port = config.GetValue("Server:Port", 4010);
        logging.LogInformation(1000, "Starting server on TCP port {p}...", port);
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        while(!stoppingToken.IsCancellationRequested)
        {
            var connection = await listener.AcceptTcpClientAsync(stoppingToken);
            logging.LogInformation("Accepted connection request<{n}> from {c}", Environment.TickCount, connection.Client.RemoteEndPoint);
            OnConnect(connection);
        }
    }

    private async void OnConnect(TcpClient client)
    {
        try
        {
            using var reader = new StreamReader(client.GetStream());
            using var writer = new StreamWriter(client.GetStream()) { AutoFlush = true };
            await protocol.ExchangeAsync(reader, writer);
        }
        catch(Exception ex)
        {
            logging.LogError(ex, "Communication failure");
        }
        client.Close();
    }
}