using DemoApp.Layers.DataAccess;
using DemoApp.Layers.UserInterface;

IShopModel model = new NetItemStore(args[0]);
ShopView view = new ShopView(model);
view.Render();

