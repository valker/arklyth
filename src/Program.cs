namespace arklyth;

public static class Program
{
    public static void Main()
    {
        var sim = new Simulator();
        var sourceRate = 10.0; // per second
        var seed = 42;
        var rnd = new Random(seed);
        IRandomDist
            interArrival = new ExpDist(sourceRate, seed + 1); // note: ExpDist interprets lambda; adjust if needed.

        var nodeA = new Node("A", sim, workers: 2, serviceDist: new ExpDist(2.0, seed + 2));
        var sink = new Node("SINK", sim, workers: 1000, serviceDist: new ConstDist(0.0));
        nodeA.OnComplete = (req) =>
        {
            // collect metrics
            double latency = req.FinishTime - req.CreateTime;
            Console.WriteLine($"Req {req.Id} finished at {sim.Now:F4}, latency={latency:F4}");
            sink.Receive(req);
        };

        long idCounter = 0;
        // source: schedule first arrival at t=0
        sim.ScheduleAt(0.0, () =>
        {
            // generate repeating arrivals
            void scheduleNext()
            {
                double ia = interArrival.Sample();
                sim.Schedule(ia, () =>
                {
                    var req = new Request(idCounter++, sim.Now);
                    nodeA.Receive(req);
                    scheduleNext();
                });
            }

            scheduleNext();
        });

        sim.RunUntil(until: 10.0);
        Console.WriteLine("Done, sim time = " + sim.Now);
    }
}