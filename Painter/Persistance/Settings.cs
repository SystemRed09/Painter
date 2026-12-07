using System.Text.Json;

namespace Painter.Persistance;

public class Settings {
    public static string rl { private get; set; }
    private static string SettingsFilePath => rl + "/paintSettings.json";
    
    public List<string> OwnedPaints;

    public Settings() { Load(); }

    public void Load() {
        if (!File.Exists(SettingsFilePath)) {
            Save();
            OwnedPaints = new List<string>();
            return;
        }
        
        using (StreamReader r = new StreamReader(SettingsFilePath)) {
            OwnedPaints = JsonSerializer.Deserialize<List<string>>(r.ReadToEnd(),
                new JsonSerializerOptions() { IncludeFields = true })!;
        }
    }

    public void Save() {
        using (StreamWriter w = new StreamWriter(SettingsFilePath)) {
            w.Write(JsonSerializer.Serialize<List<string>>(OwnedPaints, 
                new JsonSerializerOptions() {IncludeFields = true, WriteIndented = true}));
        }
    }
    
    public void AddPaint(string paint) {
        if (OwnedPaints.Contains(paint)) { return; }
        OwnedPaints.Add(paint);
    }

    public void RemovePaint(string paint) {
        if (!OwnedPaints.Contains(paint)) { return; }
        OwnedPaints.Remove(paint);
    }
}