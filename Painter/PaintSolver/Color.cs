namespace Painter.PaintSolver;

public static class Color {
    private static readonly Dictionary<string, int> ColorValues;
    
    public static readonly string[] Names;
    
    public static Vector3 ToVector(string s) => Vector3.FromHex(ColorValues[s]);

    static Color() {
        ColorValues = PaintsDb.Load();
        Names = ColorValues.Keys.ToArray();
    }
}