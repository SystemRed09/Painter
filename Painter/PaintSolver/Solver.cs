namespace Painter.PaintSolver;

public struct Step {
    public string Name;
    public double Percentage;
}

public class Solver {
    public Vector3 Target { get; init; }
    public int Steps { get; init; } = 0;

    public List<Step> Solve() {
        if (Target is null || Steps < 1) {
            throw new ArgumentException("Target and Steps must be set");
        }
        List<Step> steps = new List<Step>() {
            new Step() { Name = _getFirstColor(), Percentage = 1 }
        };
        Vector3 loc = Color.ToVector(steps[0].Name);
        
        for (int i = 0; i < Steps; i++) {
            steps.Add(_stepNext(loc, out loc));
        }
        
        return steps;
    }

    private Step _stepNext(Vector3 start, out Vector3 location) {
        Dictionary<double, Step> distanceSteps = new();
        foreach (string name in Color.Names) {
            double perc =  _testAllPercentageSteps(start, Color.ToVector(name));
            distanceSteps.Add(Vector3.FromWeighted(start, Color.ToVector(name), perc).DistanceTo(Target), 
                new Step() { Name = name, Percentage = perc});
        }

        Step nearest = distanceSteps[distanceSteps.Keys.Max(n => n)];
        location = Vector3.FromWeighted(start, Color.ToVector(nearest.Name), nearest.Percentage);
        return nearest;
    }

    private string _getFirstColor() {
        string best = Color.Names[0];
        foreach (string name in Color.Names) {
            if (Color.ToVector(name).DistanceTo(Target) < Color.ToVector(best).DistanceTo(Target)) {
                best = name;
            }
        }
        return best;
    }

    private uint _pSteps = 10;
    private double _testAllPercentageSteps(Vector3 a, Vector3 b) {
        double best = 0;
        Vector3 bestVector = a;
        for (int i = 1; i <= _pSteps; i++) {
            Vector3 dV = Vector3.FromWeighted(a, b, i / _pSteps);
            if (dV.DistanceTo(Target) < bestVector.DistanceTo(Target)) {
                best = i / _pSteps;
                bestVector = dV;
            }
        }
        return best;
    }
}