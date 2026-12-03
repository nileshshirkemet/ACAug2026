namespace DemoApp;

class Program
{
    static void Main(string[] args)
    {
        if(args.Length > 1)
        {
            Investment inv = new Investment
            {
                Installment = decimal.Parse(args[0]),
                Years = int.Parse(args[1])
            };
            //passing anonymous method
            Console.WriteLine("Future value in riskless investment: {0:0.00}", inv.FutureValue(delegate(int n) { return n < 5 ? 0.06f : 0.07f; }));
            float m = 0.08f;
            //passing lambda-expression capturing local variable m by reference
            Console.WriteLine("Future value in riskful investment : {0:0.00}", inv.FutureValue(n => m + 0.005f * (n / 3)));
        }
        else
        {
            //type is required for parameter in lambda-expression
            //for inferring the delegate type (Action<string>)
            var a = (string p) => Console.WriteLine($"Hi {p}!");
            a += p => Console.WriteLine($"Bye {p}!");
            a("Jack");
        }
    }
}
