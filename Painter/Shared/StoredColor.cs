using Painter.PaintSolver;

namespace Painter.Shared;

public struct StoredColor {
    public Vector3 Target;
    public int Steps;
    public int SubSteps;
    public double Accuracy;
}