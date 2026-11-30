namespace DemoApp;

delegate float Interest(int period);

class Investment
{
    public decimal Installment { get; init; }

    public int Years { get; init; }

    public decimal FutureValue(Interest rate)
    {
        float i = rate(Years);
        double j = (Math.Pow(1 + i, Years) - 1) / i;
        return (decimal)j * Installment;
    }

}