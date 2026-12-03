namespace Finance.Policies;

public class CarLoan : PersonalLoan
{
    //method hiding: defining a 'new' method in the derived class
    //whose declaration matches with the declaration of a method
    //it inherits from base class, this should NOT BE DONE because
    //such a method does not support polymorphic dispatch
    public new float Common(decimal amount, int period)
    {
        return (amount < 750000 ? 11 : 12) + (period > 4 ? 0.5f : 0);
    }
}
