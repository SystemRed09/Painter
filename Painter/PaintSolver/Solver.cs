namespace Painter.PaintSolver;

public struct Step {
    public string Name;
    public double Percentage;
}

public class Solver {
    public Vector3 Target { get; init; }
    public int Steps { get; init; } = 0;
    public int SubSteps { get; init; } = 0;
    public double Accuracy { get; init; } = 0;

    public (List<Step>, Vector3) Solve() {
        Vector3 end = new Vector3(0, 0, 0);
        if (Target is null || Steps < 1) {
            throw new ArgumentException("Target and Steps must be set");
        }
        List<Step> steps = new List<Step>() {
            new Step() { Name = _getFirstColor(), Percentage = 1 }
        };
        
        if (Steps < 2) { return (steps, Color.ToVector(steps[0].Name) ); }
        
        Vector3 loc = Color.ToVector(steps[0].Name);
        
        for (int i = 1; i < Steps; i++) {
            Step s = _stepNext(loc, out end);
            if (end.DistanceTo(Target) < Accuracy * 256d) { return (steps, end); }
            if (loc.DistanceTo(Target) < end.DistanceTo(Target)) { return (steps, end); }
            steps.Add(s);
            loc = end;
        }
        
        return (steps, end);
    }

    private Step _stepNext(Vector3 start, out Vector3 end) {
        Dictionary<double, Step> distanceSteps = new();

        foreach (string color in Color.Names) {
            Vector3 colorVector = Color.ToVector(color);
            if (colorVector.DistanceTo(start) < 0.01) { continue; } // If we are at the start, ignore
            double bestPercent = _testAllPercentageSteps(colorVector, start); // Get best percent
            double bestDistanceByPercent = Vector3.FromWeighted(start, colorVector, bestPercent).DistanceTo(Target); // Distance to Target by best percent
            distanceSteps.TryAdd(bestDistanceByPercent, new Step() {Name = color, Percentage = bestPercent}); // Map the step to the best distance it has
        }

        double bestDistance = double.MaxValue;
        foreach (double distance in distanceSteps.Keys) { 
            bestDistance = (distance < bestDistance) ? distance : bestDistance;
        }
        Step nearest = distanceSteps[bestDistance];
        end = Vector3.FromWeighted(start, Color.ToVector(nearest.Name), nearest.Percentage);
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
    
    private double _testAllPercentageSteps(Vector3 start, Vector3 stop) {
        double bestPercent = 0;
        Vector3 bestVector = start;
        for (int i = 1; i < SubSteps; i++) {
            Vector3 dV = Vector3.FromWeighted(start, stop, i /  (double)SubSteps);
            
            if (dV.DistanceTo(Target) > bestVector.DistanceTo(Target)) {
                return bestPercent;
            }
            bestPercent = (i / (double)SubSteps);
            bestVector = dV;
        }
        return bestPercent;
    }
}