package app;

import java.io.BufferedReader;
import java.io.FileInputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.PrintWriter;
import java.net.ServerSocket;
import java.net.Socket;
import java.util.Properties;

public class Program {
    
    static Properties store = new Properties();

    public static void main(String[] args) throws Throwable {
        var doc = new FileInputStream("catalog.txt");
        store.load(doc);
        doc.close();
        System.out.println("Starting server on TCP port 4030...");
        //Step 1
        var listener = new ServerSocket(4030);
        while(listener.isBound()){
            //Step 2
            var connection = listener.accept();
            //Step 3
            Thread.ofPlatform().start(() -> onConnect(connection));
        }
        listener.close();
    }

    private static void onConnect(Socket client){
        try(client){
            //3a
            var remoteIn = client.getInputStream();
            var reader = new BufferedReader(new InputStreamReader(remoteIn));
            var remoteOut = client.getOutputStream();
            var writer = new PrintWriter(new OutputStreamWriter(remoteOut));
            //3b
            writer.println("Welcome to MET-OFFICE supplies");
            writer.flush();
            String name = reader.readLine();
            String info = store.getProperty(name);
            if(info != null){
                writer.println(info);
                writer.flush();
            }
            writer.close();
            reader.close();
        }catch(Exception e){
            System.out.printf("Communication failure: %s%n", e);
        }
        //3c: client is auto-closeable
    }
}
