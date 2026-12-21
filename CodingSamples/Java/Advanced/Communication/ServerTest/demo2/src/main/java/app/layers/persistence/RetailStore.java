package app.layers.persistence;

import java.io.FileInputStream;
import java.io.IOException;
import java.util.Arrays;

import org.springframework.context.annotation.Primary;
import org.springframework.stereotype.Service;

import com.fasterxml.jackson.databind.json.JsonMapper;

@Service
@Primary
public class RetailStore implements Inventory {
    
    private final ItemInfo[] items;

    public RetailStore() throws IOException {
        try(var doc = new FileInputStream("catalogs/primary.json")){
            items = JsonMapper.builder()
                .build()
                .readValue(doc, ItemInfo[].class);
        }
    }

    public ItemInfo fetchItem(String name){
        return Arrays.stream(items)
            .filter(i -> i.id().equals(name))
            .findFirst()
            .orElse(null);
    }
}
