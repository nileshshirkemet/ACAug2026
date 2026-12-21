package app.layers.persistence;

import java.io.BufferedReader;
import java.io.FileReader;
import java.io.IOException;

import org.springframework.context.annotation.Scope;
import org.springframework.stereotype.Service;

@Service("bulk")
@Scope("prototype")
public class WholesaleStore implements Inventory {
    
    public ItemInfo fetchItem(String name) {
        try(var doc = new BufferedReader(new FileReader("catalogs/secondary.csv"))){
            return doc.lines()
                .skip(1)
                .filter(line -> line.startsWith(name))
                .map(line -> line.split(","))
                .map(segs -> new ItemInfo(
                    segs[0], 
                    Double.parseDouble(segs[1]), 
                    Integer.parseInt(segs[2])
                ))
                .findFirst()
                .orElse(null);
        }catch(IOException e){
            throw new RuntimeException(e);
        }
    }
} 
