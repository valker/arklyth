namespace arklyth;

public interface ISimulator
{
    double Now { get; }
    void Schedule(double timeFromNow, Action action);
    void ScheduleAt(double time, Action action);
    void RunUntil(double until, int maxEvents = 10000000);
}