namespace arklyth;

public class Node
{
    /// <summary>
    /// Имя узла (подходит для отображения на представлении)
    /// </summary>
    public string Name;

    /// <summary>
    /// Максимальное количество параллельно выполняющихся запросов. Когда запросов больше, следующий запрос кладётся в очередь, но его обработка откладывается до момента освобождения "обработчика"
    /// </summary>
    public int Workers;
    
    /// <summary>
    /// Очередь запросов на обработку
    /// </summary>
    public Queue<Request> Q = new Queue<Request>();
    
    /// <summary>
    /// Количество параллельно обрабатываемых запросов
    /// </summary>
    public int Busy = 0;
    
    /// <summary>
    /// Генератор случайных чисел
    /// </summary>
    public IRandomDist ServiceDist;
    
    /// <summary>
    /// Симулятор
    /// </summary>
    public ISimulator Sim;
    public Action<Request>? OnComplete; // where to send next

    public Node(string name, ISimulator sim, int workers, IRandomDist serviceDist)
    {
        Name = name;
        Sim = sim;
        Workers = workers;
        ServiceDist = serviceDist;
    }

    public void Receive(Request r)
    {
        r.EnterQueueTime = Sim.Now;
        Q.Enqueue(r);
        TryStart();
    }

    private void TryStart()
    {
        while (Busy < Workers && Q.Count > 0)
        {
            var req = Q.Dequeue();
            Busy++;
            req.ServiceStartTime = Sim.Now;
            double serviceTime = ServiceDist.Sample();
            Sim.Schedule(serviceTime, () =>
            {
                req.FinishTime = Sim.Now;
                Busy--;
                OnComplete?.Invoke(req);
                TryStart();
            });
        }
    }
}