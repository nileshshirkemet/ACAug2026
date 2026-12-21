package app.layers.communication;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.PrintWriter;

import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Service;

import app.layers.persistence.Inventory;

@Service
public class ShopProtocol {

    private final Inventory storeroom;

    private final Inventory warehouse;

    public ShopProtocol(Inventory storeroom, @Qualifier("bulk") Inventory warehouse){
        this.storeroom = storeroom;
        this.warehouse = warehouse;
    }
    
    public void exchange(BufferedReader reader, PrintWriter writer) throws IOException {
        writer.println("Welcome to MET-DIGITAL supplies.");
        String name = reader.readLine();
        var info = storeroom.fetchItem(name);
        if(info == null)
            info = warehouse.fetchItem(name);
        if(info != null)
            writer.printf("COST is %.2f with STOCK of %d%n", info.cost(), info.stock());
    }
}
