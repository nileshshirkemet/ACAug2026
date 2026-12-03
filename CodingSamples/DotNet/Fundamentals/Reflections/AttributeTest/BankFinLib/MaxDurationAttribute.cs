namespace Finance;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
public class MaxDurationAttribute(int years = 5) : Attribute
{
    public int Limit { get; set; } = years;
}