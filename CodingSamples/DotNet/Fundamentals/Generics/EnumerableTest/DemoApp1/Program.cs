using DemoApp;
using DemoApp.Common;

SimpleStack<string> a = new SimpleStack<string>();
a.Push("Monday");
a.Push("Tuesday");
a.Push("Wednesday");
a.Push("Thursday");
a.Push("Friday");
for(var i = a.GetEnumerator(); i.MoveNext();)
    Console.WriteLine(i.Current);
Console.WriteLine("---------------------");
a[2] = "Holiday";
while(!a.Empty())
    Console.WriteLine(a.Pop());
Console.WriteLine("---------------------");
SimpleStack<double> b = new SimpleStack<double>();
b.Push(42.31);
b.Push(86.52);
b.Push(74.93);
b.Push(35.14);
foreach(double d in b)
    Console.WriteLine(d);
Console.WriteLine("---------------------");
//passing parameters by name
var c = Interval.Sequence(count: 6, min: 100, max: 500);
foreach(var i in c)
    Console.WriteLine(i);
