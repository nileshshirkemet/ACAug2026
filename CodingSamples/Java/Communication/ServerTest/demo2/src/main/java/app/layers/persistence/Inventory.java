package app.layers.persistence;

public interface Inventory {
    ItemInfo fetchItem(String name);
}
