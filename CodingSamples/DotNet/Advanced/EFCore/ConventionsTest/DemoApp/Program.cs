using DemoApp.Tourism;

using var site = new SiteDbContext();
if(args.Length > 0)
{
    var visitor = site.Visitors.Find(args[0]);
    if(visitor is null)
    {
        visitor = new Visitor { Id = args[0] };
        site.Visitors.Add(visitor);
    }
    visitor.VisitCount += 1;
    visitor.LastVisit = DateTime.Now;
    site.SaveChanges();
    Console.WriteLine("Welcome {0}", visitor.Id);
}
else
{
    foreach(var entry in site.Visitors)
        Console.WriteLine("{0, -12}{1, -16}{2, 8}", entry.Id, entry.LastVisit, entry.VisitCount);
}
