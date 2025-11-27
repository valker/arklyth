namespace arklyth;

public class ConstDist : IRandomDist
{
    double v;

    public ConstDist(double v)
    {
        this.v = v;
    }

    public double Sample() => v;
}