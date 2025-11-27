namespace arklyth;

public class Simulator : ISimulator
{
    private SortedSet<(Event ev, Guid id)> queue = new(Comparer<(Event ev, Guid id)>.Create((a, b) =>
        {
            int c = a.ev.Time.CompareTo(b.ev.Time);
            if (c != 0) return c;
            return a.id.CompareTo(b.id);
        }
    ));

    public double Now { get; private set; } = 0.0;
    private long evCounter = 0;

    public void Schedule(double timeFromNow, Action action)
    {
        var ev = new Event(Now + timeFromNow, action);
        queue.Add((ev, Guid.NewGuid()));
    }

    public void ScheduleAt(double time, Action action)
    {
        var ev = new Event(time, action);
        queue.Add((ev, Guid.NewGuid()));
    }

    public void RunUntil(double until, int maxEvents = 10000000)
    {
        int processed = 0;
        while (queue.Count > 0 && processed < maxEvents)
        {
            var item = queue.Min;
            queue.Remove(item);
            var ev = item.ev;
            Now = ev.Time;
            if (Now > until) break;
            try
            {
                ev.Action();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Event error: " + ex.Message);
            }

            processed++;
        }
    }
}