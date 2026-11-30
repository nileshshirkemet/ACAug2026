namespace DemoApp;

//struct type inherits from System.ValueType which provides
//proper overrides for GetHashCode() and Equals() methods
readonly struct Interval(int min, int sec) : IComparable<Interval>
{
    public int Minutes { get; } = min + sec / 60;

    public int Seconds { get; } = sec % 60;

    public int Time()
    {
        return 60 * Minutes + Seconds;
    }

    public static Interval operator+(Interval lhs, Interval rhs)
    {
        return new Interval(lhs.Minutes + rhs.Minutes, lhs.Seconds + rhs.Seconds);
    }

    public override string ToString()
    {
        if(Seconds < 10)
            return Minutes + ":0" + Seconds;
        return Minutes + ":" + Seconds;
    }


    public int CompareTo(Interval that)
    {
        return this.Time() -  that.Time();
    }
}
