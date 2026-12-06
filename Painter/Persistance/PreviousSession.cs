using System.Text.Json;
using Painter.PaintSolver;
using Painter.Shared;

namespace Painter.Persistance;

public static class PreviousSession {
    private static readonly string SessionFilePath = "/home/parkerk/Documents/paintSession.json";
    public static List<StoredColor>? SessionColorOptions { get; private set; }

    public static void Load() {
        try {
            using (StreamReader r = new StreamReader(SessionFilePath)) {
                SessionColorOptions = JsonSerializer.Deserialize<List<StoredColor>>(r.Read(),
                    new JsonSerializerOptions() { IncludeFields = true })!;
            }
        }
        catch (Exception e) { }
    }

    public static void Save(List<StoredColor> colors) {
        SessionColorOptions = colors;
        using (StreamWriter w = new StreamWriter(SessionFilePath)) {
            w.Write(JsonSerializer.Serialize(SessionColorOptions, 
                new JsonSerializerOptions() {IncludeFields = true}));
        }
    }
}