namespace DemoApp;

class Program
{
    class Schemes(float min)
    {
        public static float Iron(int period)
        {
            return period < 5 ? 0.06f : 0.07f;
        }

        public float Gold(int period)
        {
            return min + 0.005f * (period / 3);
        }

        public static void Meet(string person)
        {
            Console.WriteLine($"Hi {person}!");
        }

        public static void Leave(string person)
        {
            Console.WriteLine($"Bye {person}!");
        }
    }

    static void Main(string[] args)
    {
        if(args.Length > 1)
        {
            Investment inv = new Investment
            {
                Installment = decimal.Parse(args[0]),
                Years = int.Parse(args[1])
            };
            Console.WriteLine("Future value in riskless investment: {0:0.00}", inv.FutureValue(Schemes.Iron));
            Schemes scheme = new Schemes(0.08f);
            Console.WriteLine("Future value in riskful investment : {0:0.00}", inv.FutureValue(scheme.Gold));
        }
        else
        {
            Action<string> a = Schemes.Meet;
            a += Schemes.Leave;
            a("Jack");
        }
    }
}
