using System.Reflection;
using Finance;

namespace DemoApp;

class Program
{
    static void Main(string[] args)
    {
        decimal p = decimal.Parse(args[0]);
        Type t = Type.GetType($"Finance.Policies.{args[1]}Loan,Finance");
        dynamic policy = Activator.CreateInstance(t); //runtime activation
        int m = 10;
        for(int n = 1; n <= m; ++n)
        {
            float r;
            if(args.Length < 3)
                r = policy.Common(p, n); //dynamic-binding
            else
                //late-bnding: method lookup, verify binding, box arguments and dispatch call
                r = (float) t.InvokeMember(args[2], BindingFlags.InvokeMethod, null, policy, new object[]{p, n}) ;
            decimal emi = LoanHelper.MonthlyInstallment(p, n, r);
            Console.WriteLine("{0, -6}{1, 16:0.00}", n, emi);
        }
    }
}
