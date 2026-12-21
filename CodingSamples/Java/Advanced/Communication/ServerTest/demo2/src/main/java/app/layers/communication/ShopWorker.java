package app.layers.communication;

import java.io.BufferedReader;
import java.io.PrintWriter;
import java.net.InetSocketAddress;
import java.nio.channels.Channels;
import java.nio.channels.ServerSocketChannel;
import java.nio.channels.SocketChannel;
import java.nio.charset.StandardCharsets;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.springframework.core.env.Environment;
import org.springframework.stereotype.Service;

import app.common.SimpleCounter;

@Service
public class ShopWorker {
    
    private final Logger logging = Logger.getLogger("a.l.c.ShopWorker");

    private final Environment config;

    private final ShopProtocol protocol;

    private final SimpleCounter counting;

    public ShopWorker(Environment config, ShopProtocol protocol, SimpleCounter counting) {
        this.config = config;
        this.protocol = protocol;
        this.counting = counting;
    }

    public void run() throws Exception {
        int port = config.getProperty("server.port", int.class, 4020);
        logging.log(Level.INFO, String.format("Starting server on TCP port %d...", port));
        var listener = ServerSocketChannel.open();
        listener.bind(new InetSocketAddress(port));
        while(true){
            var connection = listener.accept();
            logging.log(Level.INFO, String.format("Accepted connection request<%d> from %s", counting.nextCount(), connection.getRemoteAddress()));
            Thread.ofVirtual().start(() -> onConnect(connection));
        }
    }

    private void onConnect(SocketChannel client) {
        try(client){
            var reader = new BufferedReader(Channels.newReader(client, StandardCharsets.UTF_8));
            var writer = new PrintWriter(Channels.newWriter(client, StandardCharsets.UTF_8), true);
            protocol.exchange(reader, writer);
            writer.close();
            reader.close();
        }catch(Exception e){
            logging.log(Level.SEVERE, "Communication failure", e);
        }
    }
}
