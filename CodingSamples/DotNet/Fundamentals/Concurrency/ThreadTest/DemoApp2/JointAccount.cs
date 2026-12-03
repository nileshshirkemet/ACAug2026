namespace DemoApp;

class JointAccount
{
    public int Balance { get; private set; }

    public bool Withdraw(int amount)
    {
        bool success = false;
        //acquire the lock associated with 'this' object if is currently 
        //available or wait for this lock to be released
        Monitor.Enter(this); 
        try
        {
            if(Balance >= amount)
            {
                Balance = Work(Balance, amount, -1);
                success = true;
            }
        }
        finally
        {
            Monitor.Exit(this); //release the lock associated with 'this' object
        }
        return success;
    }

    public void Deposit(int amount)
    {
        lock(this)
        {
            Balance = Work(Balance, amount, 1);
            //signal the lock associated with 'this' object
            Monitor.Pulse(this);
        }
    }

    public bool WithdrawAfterDeposit(int amount)
    {
        lock(this)
        {
            //release the lock associated with 'this' object,
            //wait for this lock to be signalled and
            //resume execution after reacquiring the lock
            Monitor.Wait(this);
            return Withdraw(amount);
        }
    }

    private static int Work(int bal, int amt, int op)
    {
        Thread.Sleep(amt / 100);
        return bal + op * amt;
    }
}