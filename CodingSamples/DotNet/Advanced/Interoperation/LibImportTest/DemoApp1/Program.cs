using System.Runtime.InteropServices;

namespace DemoApp;

class Program
{
    [DllImport("dijkstra", EntryPoint = "gcd")]
    extern static nint GreatestDivisor(nint first, nint second);

    static void Main(string[] args)
    {
        nint m = nint.Parse(args[0]);
        nint n = nint.Parse(args[1]);
        Console.WriteLine("G.C.D = {0}", GreatestDivisor(m, n));
    }
}
