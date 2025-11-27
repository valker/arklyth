namespace arklyth;

public class ExpDist : IRandomDist
{
    Random rnd;
    double lambda;

    public ExpDist(double lambda, int seed)
    {
        this.lambda = lambda;
        rnd = new Random(seed);
    }

    public double Sample()
    {
        return -Math.Log(1.0 - rnd.NextDouble()) / lambda;
    }
}