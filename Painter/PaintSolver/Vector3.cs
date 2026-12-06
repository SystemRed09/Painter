namespace Painter.PaintSolver;

public class Vector3 {
    public double X { get; init; }
    public double Y { get; init; }
    public double Z { get; init; }
    
    public Vector3(double x, double y, double z) {
        X = x;
        Y = y;
        Z = z;
    }

    public double DistanceTo(Vector3 other) => Math.Sqrt(
        Math.Pow(other.X - X, 2) + Math.Pow(other.Y - Y, 2) + Math.Pow(other.Z - Z, 2)
    );
    
    public Vector3 AverageBetween(Vector3 other) => new Vector3(
        (X + other.X) / 2,
        (Y + other.Y) / 2,
        (Z + other.Z) / 2
    );

    public static Vector3 FromHex(int hexCode) => new Vector3(
        (double)((hexCode >> 16) & 255),
        (double)((hexCode >> 8) & 255),
        (double)(hexCode & 255)
    );

    public static Vector3 FromWeighted(Vector3 a, Vector3 b, double weight) => new Vector3(
        (b.X - a.X) * weight + a.X,
        (b.Y - a.Y) * weight + a.Y,
        (b.Z - a.Z) * weight + a.Z
    );

    public override string ToString() => $"Vector3 @ {X}, {Y}, {Z}";

    public bool Equals(Vector3 other) {
        return X ==  other.X && Y == other.Y && Z == other.Z;
    }
}