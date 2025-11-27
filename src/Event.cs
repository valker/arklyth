namespace arklyth;

public class Event : IComparable<Event>
{
    public double Time;
    public Action Action;
    public int Id; // optional

    public Event(double t, Action a)
    {
        Time = t;
        Action = a;
    }

    public int CompareTo(Event other)
    {
        int c = Time.CompareTo(other.Time);
        if (c != 0) return c;
        return Id.CompareTo(other.Id);
    }
}