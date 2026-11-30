using Taxation;

namespace DemoApp;

class Auditor : IDisposable
{
    internal Auditor()
    {
        //using interpolated ($ prefixed) string
        Console.WriteLine($"Auditor Log[{DateTime.Now}] - opening audit session...");
    }

    public void Audit(string id, ITaxPayer person)
    {
        if(id.Length < 4)
            throw new ArgumentException("Invalid ID");
        decimal charges = person.Category == "Laborer" ? 100 : 500;
        decimal payment = person.IncomeTax() + charges;
        Console.WriteLine($"Total Tax Payment: {payment:0.00}");
    }

    public void Dispose()
    {
        Console.WriteLine($"Auditor Log[{DateTime.Now}] - closing audit session...");
    }
}