using System.Text.Json;
using Painter.PaintSolver;
using Painter.Shared;

namespace Painter.Persistance;

public static class PreviousSession {
    public static string rl { private get; set; }
    private static string SessionFilePath => rl + "/paintSession.json";
    public static List<StoredColor> SessionColorOptions { get; private set; }

    public static void Load() {
        if (!File.Exists(SessionFilePath)) {
            Save(new List<StoredColor?>());
        }
        
        using (StreamReader r = new StreamReader(SessionFilePath)) {
            SessionColorOptions = JsonSerializer.Deserialize<List<StoredColor>>(r.ReadToEnd(),
                new JsonSerializerOptions() { IncludeFields = true })!;
        }
    }

    public static void Save(List<StoredColor?> colors) {
        SessionColorOptions = colors;
        using (StreamWriter w = new StreamWriter(SessionFilePath)) {
            w.Write(JsonSerializer.Serialize<List<StoredColor>>(SessionColorOptions, 
                new JsonSerializerOptions() {IncludeFields = true, WriteIndented = true}));
        }
    }
}