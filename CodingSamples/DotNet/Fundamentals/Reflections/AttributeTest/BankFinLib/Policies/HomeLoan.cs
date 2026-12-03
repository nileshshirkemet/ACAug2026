namespace Finance.Policies;

[Marginal]
public class HomeLoan
{
    public float Common(decimal amount, int period) => amount < 50_00_000 ? 8.5f : 8.0f;

    [MaxDuration(Limit = 12)]
    public float Welfare(decimal amount, int period) => 0.6f * Common(amount, period);

    public float Woman(decimal amount, int period) => Common(amount, period) - 1;
}