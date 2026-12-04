ulong m = ulong.Parse(args[0]);
int n = int.Parse(args[1]);
unsafe
{
    //Span<T> provides a common abstraction fpr referring to
    //elements or type T in a buffer which is either on 
    //stack(identified by T*) or on the heap(identified by T[])
    if(n < 5)
    {
        Span<ulong> primes = stackalloc ulong[n];
        FetchPrimes(m, n, primes, null);
        PrintPrimes("All", primes);
    }
    else
    {
        Span<ulong> primes = new ulong[n];
        FetchPrimes(m, n, primes, &IsFavorite);
        PrintPrimes("Favorite", primes);
    }
}

