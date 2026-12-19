namespace Shopping.Tests;

[TestClass]
public sealed class TestCustomerModel
{
    private readonly CustomerModel model = new();

    [TestMethod]
    public async Task TestLoadOrders()
    {
        var result = await model.LoadOrdersAsync("CU201");
        Assert.IsNotEmpty(result);
    }

    [TestMethod]
    public async Task TestSaveOrder()
    {
        var result = await model.SaveOrderAsync("CU201", 201, 10);
        Assert.IsGreaterThan(2000, result.Id);
    }
}
