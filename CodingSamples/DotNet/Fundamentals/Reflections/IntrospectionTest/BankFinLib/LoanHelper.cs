namespace Finance;

public static class LoanHelper
{
    public static decimal MonthlyInstallment(decimal loan, int years, float rate)
    {
        float i = rate / 1200;
        int m = 12 * years;
        double g = i / (1 - Math.Pow(1 + i, -m));
        return (decimal)g * loan;
    }
}