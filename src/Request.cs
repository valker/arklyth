namespace arklyth;

public class Request
{
    public long Id;
    public double CreateTime;
    public double EnterQueueTime;
    public double ServiceStartTime;
    public double FinishTime;

    public Request(long id, double now)
    {
        Id = id;
        CreateTime = now;
    }
}