using System.Text.Json;

namespace Painter.PaintSolver;


public static class PaintsDb {
    private static readonly string PaintsFilePath = "/home/parkerk/Documents/paints.json";
    
    public static Dictionary<string, int> Load() {
        Dictionary<string, int> o;
        try {
            using (StreamReader s = new StreamReader(PaintsFilePath)) {
                o = JsonSerializer.Deserialize<Dictionary<string, int>>(s.ReadToEnd())!;
            }
        }
        catch (FileNotFoundException) { return new Dictionary<string, int>(); }
        return o;
    }
    
    public static void Save(Dictionary<string, int> paints) {
        using (StreamWriter s = new StreamWriter(PaintsFilePath)) {
            s.Write(JsonSerializer.Serialize(paints));
        }
    }
    
    public static void Append(string paintName, int paintValue) {
        Dictionary<string, int> p = Load();
        p.Add(paintName, paintValue);
        Save(p);
    }
}