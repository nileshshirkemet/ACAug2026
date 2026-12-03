namespace Finance.Policies;

public class EducationLoan
{
    [MaxDuration]
    public float Common(decimal amount, int period) => 6.0f;

    public float Merit(decimal amount, int period) => 4.0f;
}