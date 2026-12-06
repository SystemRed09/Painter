using System.Text.Json;

namespace Painter.Persistance;

public class Settings {
    private static readonly string SettingsFilePath = "/home/parkerk/Documents/paintSettings.json";
    
    public List<string> OwnedPaints;

    public Settings() {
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