using DemoApp;

if(args.Length == 0)
{
    //var store = new List<Interval>();
    //var store = new HashSet<Interval>();
    var store = new SortedSet<Interval>();
    store.Add(new Interval(4, 31));
    store.Add(new Interval(6, 42));
    store.Add(new Interval(5, 13));
    store.Add(new Interval(7, 24));
    store.Add(new Interval(3, 55));
    store.Add(new Interval(2, 151));
    foreach(var entry in store)
        Console.WriteLine(entry);
}
else
{
    //var store = new Dictionary<string, Interval>();
    //var store = new SortedDictionary<string, Interval>();
    var store = new SortedList<string, Interval>();
    store.Add("monday", new Interval(4, 31));
    store.Add("tuesday", new Interval(6, 42));
    store.Add("wednesday", new Interval(5, 13));
    store.Add("thursday", new Interval(7, 24));
    store["friday"] = new Interval(3, 55);
    store["monday"] = new Interval(2, 31);
    if(store.TryGetValue(args[0], out Interval val))
    {
        Console.WriteLine("Interval = {0}", val);
    }
    else
    {
        foreach(var entry in store)
        {
            Console.WriteLine("{0, -16}{1, 8}", entry.Key, entry.Value);
        }
    }

}
