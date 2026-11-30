using Taxation;

namespace DemoApp;

class Program
{
    static void DoAuditing(string name, int count)
    {
        //using statement provides a scope to a local variable whose type
        //implements IDisposable so that the Dispose method is automatically
        //called for this variable at the end of its scope
        using var a = new Auditor();
        if(count > 10)
            a.Audit(name, new Worker(count));
        else
            a.Audit(name, new Supervisor(count));
    }

    static void Main(string[] args)
    {
        try
        {
            string n = args[0].ToUpper();
            int m = int.Parse(args[1]);
            DoAuditing(n, m);
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
