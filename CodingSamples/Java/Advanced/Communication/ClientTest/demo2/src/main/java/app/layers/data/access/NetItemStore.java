package app.layers.data.access;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.PrintWriter;
import java.net.Socket;

public class NetItemStore implements ShopModel {

    private final String host;
    
    public NetItemStore(String host) {
        this.host = host;
    }

    @Override
    public ItemInfo findItem(String name) {
        try(var client = new Socket(host, 4030)){
            var reader = new BufferedReader(new InputStreamReader(client.getInputStream()));
            var writer = new PrintWriter(client.getOutputStream(), true); //true: enable auto-flush 
            reader.readLine();
            writer.println(name);
            String info = reader.readLine();
            writer.close();
            reader.close();
            if(info != null){
                String[] segs = info.split(" ");
                return new ItemInfo(
                    Double.parseDouble(segs[2]),
                    Integer.parseInt(segs[6])
                );
            }
            return new ItemInfo(0, 0);
        }catch(IOException e){
            throw new RuntimeException(e);
        }
    }
    
}
