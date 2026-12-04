using System.Runtime.InteropServices;

partial class Program
{
    //usage of this attribute auto-generates at compile-time 
    //a method defined with [DllImport] and additional code
    //for marshalling complex types such as  Span<T>
    [LibraryImport("native/libprimes.so", EntryPoint = "primes_fetch")]
    private static unsafe partial void FetchPrimes(ulong start, int count, Span<ulong> selected, delegate*<ulong, bool> selector);

    private static void PrintPrimes(string label, Span<ulong> source)
    {
        Console.Write("{0} Primes:", label);
        foreach(ulong num in source)
            Console.Write(" {0}", num);
        Console.WriteLine();
    }

    private static bool IsFavorite(ulong prime) => (prime - 1) % 4 == 0;
}