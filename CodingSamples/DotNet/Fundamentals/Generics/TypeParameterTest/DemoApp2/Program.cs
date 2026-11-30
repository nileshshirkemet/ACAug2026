using DemoApp.Common;

namespace DemoApp;

class Program
{
    static void Show(IStackReader<object> store)
    {
        while(!store.Empty())
            Console.WriteLine(store.Pop());    
    }

    static void Main(string[] args)
    {
        SimpleStack<string> a = new SimpleStack<string>();
        a.Push("Monday");
        a.Push("Tuesday");
        a.Push("Wednesday");
        a.Push("Thursday");
        a.Push("Friday");
        //a.Push(1.25);
        Show(a);
        Console.WriteLine("---------------------");
        SimpleStack<Interval> b = new SimpleStack<Interval>();
        b.Push(new Interval(4, 31));
        b.Push(new Interval(6, 52));
        b.Push(new Interval(5, 13));
        b.Push(new Interval(3, 24));
        Show(b);
    }
}
