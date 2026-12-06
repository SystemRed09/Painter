using System.Text.Json;
using Painter.PaintSolver;
using Painter.Shared;

namespace Painter.Persistance;

public static class PreviousSession {
    private static readonly string SessionFilePath = "/home/parkerk/Documents/paintSession.json";
    private static List<StoredColor> sessionColorOptions;
    
    static PreviousSession() {
        using (StreamReader r = new StreamReader("session.json")) {
            sessionColorOptions = JsonSerializer.Deserialize<List<StoredColor>>(r.Read())!;
        }
    }

    public static void Save(List<StoredColor> colors) {
        sessionColorOptions = colors;
        using (StreamWriter w = new StreamWriter(SessionFilePath)) {
            w.Write(JsonSerializer.Serialize(sessionColorOptions));
        }
    }
}