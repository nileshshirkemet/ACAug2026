package app;

import app.layers.data.access.NetItemStore;
import app.layers.data.access.ShopModel;
import app.layers.data.access.WebItemStore;
import app.layers.user.interfaces.ShopView;

public class Program {
    
    public static void main(String[] args) throws Exception {
        ShopModel model = args.length > 0  
            ? new NetItemStore(args[0])
            : new WebItemStore();
        ShopView view = new ShopView(model);
        view.render();
    }

}

