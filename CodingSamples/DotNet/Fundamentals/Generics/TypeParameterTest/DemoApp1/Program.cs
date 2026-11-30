namespace DemoApp;

class Program
{ 
    static T Select<T>(int choice, T first, T second)
    {
        if((choice % 2) == 1)
            return first;
        return second;
    }


    static T Select<T>(T first, T second) where T: IComparable<T>
    {
        if(first.CompareTo(second) > 0)
            return first;
        return second;
    }

    static void Main(string[] args)
    {
        if(args.Length > 0 && int.TryParse(args[0], out int s))
        {
            string ss = Select(s, "Monday", "Tuesday");
            Console.WriteLine($"Selected string = {ss}");
            double sd = Select(s, 9.25, 8.75);
            Console.WriteLine($"Selected double = {sd}");
            Interval si = Select(s, new Interval(2, 30), new Interval(3, 45));
            Console.WriteLine($"Selected Interval = {si}");
        }
        else
        {
            string ss = Select("Monday", "Tuesday");
            Console.WriteLine($"Selected string = {ss}");
            double sd = Select(9.25, 8.75);
            Console.WriteLine($"Selected double = {sd}"); 
            Interval si = Select(new Interval(2, 30), new Interval(3, 45));
            Console.WriteLine($"Selected Interval = {si}");
            //Select(4.5, "June");          
        }
    }
}
