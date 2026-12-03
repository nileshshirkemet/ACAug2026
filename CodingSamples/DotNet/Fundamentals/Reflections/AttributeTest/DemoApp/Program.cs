using System.Reflection;
using Finance;
using RateFunc = System.Func<decimal, int, float>;

decimal p = decimal.Parse(args[0]);
Type t = Type.GetType($"Finance.Policies.{args[1]}Loan,BankFinLib", true);
decimal dp = t.IsDefined(typeof(MarginalAttribute)) ? 0.2m * p : 0;
p -= dp;
object policy = Activator.CreateInstance(t);
//method lookup
MethodInfo scheme = t.GetMethod(args[2], [typeof(decimal), typeof(int)]);
MaxDurationAttribute md = scheme.GetCustomAttribute<MaxDurationAttribute>();
int m = md?.Limit ?? 10; //md != null ? md.Limit : 10;
//verify binding
RateFunc rf = scheme.CreateDelegate<RateFunc>(policy); 
for(int n = 1; n <= m; ++n)
{
    //verify binding, box arguments and dispatch call
    //float r = (float) scheme.Invoke(policy, [p, n]);
    float r = rf(p, n); //dispatch call
    decimal emi = LoanHelper.MonthlyInstallment(p, n, r);
    Console.WriteLine("{0, -6}{1, 16:0.00}", n, emi);    
}
Console.WriteLine("--------------------------");
Console.WriteLine("Down Payment: {0:0.00}", dp);
