namespace Painter.PaintSolver;

public class TrieSolver {
    public Vector3 Target { get; init; }
    public int Steps { get; init; } = 0;
    public int SubSteps { get; init; } = 0;
    public double Accuracy { get; init; } = 0;

    /// <summary>
    /// Return a dictionary mapping a step to it's distance to the target
    /// </summary>
    /// <param name="start">Start Vector</param>
    /// <param name="stop">End Vector</param>
    /// <returns>Dictionary of distance:step</returns>
    private Dictionary<double, Step> _testAllPercentageSteps(Vector3 start, string stopColor) {
        Vector3 stop = Color.ToVector(stopColor);
        Dictionary<double, Step> weightedSteps = new Dictionary<double, Step>();
        for (int i = 0; i < SubSteps; i++) {
            double weight = i / (double)SubSteps;
            Vector3 dV = Vector3.FromWeighted(start, stop, weight);
            weightedSteps.TryAdd(dV.DistanceTo(Target), new Step() { Name = stopColor, Percentage = weight});
        }
        
        return  weightedSteps;
    }

    /// <summary>
    /// Get the best sub-step from a given start vector and end color
    /// </summary>
    /// <param name="start"></param>
    /// <param name="stopColor"></param>
    /// <returns></returns>
    private Step BestStep(Vector3 start, string stopColor) {
        Dictionary<double, Step> allSteps = _testAllPercentageSteps(start, stopColor);
        double m = allSteps.Keys.Max();
        return  allSteps[m];
    }
}