using System.Text.Json;

namespace Painter.PaintSolver;


public static class PaintsDb {
    public static string rl { private get; set; }
    private static string PaintsFilePath => rl + "/paints.json";
    
    public static Dictionary<string, int> Load() {
        if (!File.Exists(PaintsFilePath)) {
            Save(new Dictionary<string, int>());
        }
        using (StreamReader s = new StreamReader(PaintsFilePath)) {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(s.ReadToEnd())!;
        }
    }
    
    public static void Save(Dictionary<string, int> paints) {
        using (StreamWriter s = new StreamWriter(PaintsFilePath)) {
            s.Write(JsonSerializer.Serialize(paints, new  JsonSerializerOptions {WriteIndented = true}));
        }
    }
    
    public static void Append(string paintName, int paintValue) {
        Dictionary<string, int> p = Load();
        p.Add(paintName, paintValue);
        Save(p);
    }
}