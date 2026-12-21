package app.layers.user.interfaces;

import app.layers.data.access.ShopModel;

public class ShopView {
    
    private final ShopModel model;

    public ShopView(ShopModel model) {
        this.model = model;
    }

    public void render() {
        IO.println("Welcome Customer.");
        IO.print("Item    : ");
        String item = IO.readln();
        IO.print("Quantity: ");
        int quantity = Integer.parseInt(IO.readln());
        var info = model.findItem(item);
        if(quantity <= info.stock())
            System.out.printf("Total Payment: %.2f%n", 1.08 * quantity * info.cost());
        else
            IO.println("Not available!");
    }
}
