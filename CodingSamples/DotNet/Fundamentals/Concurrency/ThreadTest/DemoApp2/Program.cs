using DemoApp;

var acc = new JointAccount();
acc.Deposit(10000);
Console.WriteLine("Joint account opened for Jack and Jill.");
Console.WriteLine("Opening balance: {0}", acc.Balance);
var first = new Thread(() =>
{
    Console.WriteLine("Jack is withdrawing 6000 from the account...");
    if(acc.Withdraw(6000) == false)
        Console.WriteLine("Jack's withdraw operation failed!");
});
first.Start();
var second = new Thread(() =>
{
    Console.WriteLine("Jill is withdrawing 7000 from the account...");
    if(acc.Withdraw(7000) == false)
        Console.WriteLine("Jill's withdraw operation failed!");
});
second.Start();
first.Join(); //wait for first thread to exit
second.Join();
Console.WriteLine("Closing balance: {0}", acc.Balance);

