package app;

import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.io.PrintWriter;
import java.net.Socket;

public class Program {
    
    public static void main(String[] args) throws Throwable {
        //Step 1 & 2
        var client = new Socket(args[1], 4030);
        //Step 3a
        var reader = new BufferedReader(new InputStreamReader(client.getInputStream()));
        var writer = new PrintWriter(client.getOutputStream());
        //Step 3b
        System.out.println(reader.readLine());
        writer.println(args[0]);
        writer.flush();
        String info = reader.readLine();
        if(info != null)
            System.out.println(info);
        else
            IO.println("Not available!");
        writer.close();
        reader.close();
        //Step 3c
        client.close();
    }
}
