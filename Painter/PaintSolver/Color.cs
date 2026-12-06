namespace Painter.PaintSolver;

public static class Color {
    private static readonly Dictionary<string, int> ColorValues;

    public static readonly string[] AllNames;
    
    public static string[] Names;
    
    public static Vector3 ToVector(string s) => Vector3.FromHex(ColorValues[s]);

    static Color() {
        ColorValues = PaintsDb.Load();
        AllNames = ColorValues.Keys.ToArray();
        Names = AllNames; //TODO
    }
}