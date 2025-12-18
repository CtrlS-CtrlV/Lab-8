public interface IGraph
{
    void Draw();
}

public class LineGraph : IGraph
{
    public void Draw() => Console.WriteLine(" Лінійний графік побудовано.");
}

public class BarGraph : IGraph
{
    public void Draw() => Console.WriteLine(" Стовпчиковий графік побудовано.");
}

public abstract class GraphFactory
{
    public abstract IGraph CreateGraph();
}

public class LineGraphFactory : GraphFactory
{
    public override IGraph CreateGraph() => new LineGraph();
}

public class BarGraphFactory : GraphFactory
{
    public override IGraph CreateGraph() => new BarGraph();
}