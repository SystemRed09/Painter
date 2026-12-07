using System.Text.Json;

namespace Painter.Persistance;

public class Settings {
    public static string rl { private get; set; }
    private static string SettingsFilePath => rl + "/paintSettings.json";
    
    public List<string> OwnedPaints;

    public Settings() {
        if (!File.Exists(SettingsFilePath)) {
            OwnedPaints = new List<string>();
            return;
        }
        using (StreamReader r = new StreamReader(SettingsFilePath)) {
            OwnedPaints = JsonSerializer.Deserialize<List<string>>(r.ReadToEnd())!;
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