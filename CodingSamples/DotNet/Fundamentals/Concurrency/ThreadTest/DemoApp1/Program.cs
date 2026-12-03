namespace DemoApp;

class Program
{
    [ThreadStatic]
    static string target;

    static void Work(int count)
    {
        int future = Environment.TickCount + 1000 * count;
        while(Environment.TickCount < future);
    }

    static void HandleJob(int jobNo)
    {
        Console.WriteLine("Job<{0}> accepted for {1} by thread<{2}>.", jobNo, target, Environment.CurrentManagedThreadId);
        Work(jobNo);
        Console.WriteLine("Job<{0}> finished for {1}.", jobNo, target);
    }

    static void Main(string[] args)
    {
        int n = args.Length > 0 ? int.Parse(args[0]) : 1;
        Thread child = new Thread(() =>
        {
            target = "server";
            HandleJob(n);
        });
        child.IsBackground = n > 7;
        child.Start();
        target = "client";
        HandleJob(2);
    }
}
