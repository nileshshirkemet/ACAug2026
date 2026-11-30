namespace DemoApp;

class Interval(int min, int sec)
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

    public override int GetHashCode()
    {
        return Minutes + Seconds;
    }

    public override bool Equals(object other)
    {
        if(other is Interval that)
        {
            return Minutes == that.Minutes && Seconds == that.Seconds;
        }
        return false;
    }

    /*
    public static Interval[] Sequence(int min, int max, int count)
    {
        var intervals = new Interval[count];
        for(int i = 0; i < count; ++i)
        {
            int t = min + (max - min) * i / (count - 1);
            intervals[i] = new Interval(0, t);
        }
        return intervals;
    }
    */

    public static IEnumerable<Interval> Sequence(int min, int max, int count)
    {
        for(int i = 0; i < count; ++i)
        {
            int t = min + (max - min) * i / (count - 1);
            yield return new Interval(0, t);
        }
    }
}
