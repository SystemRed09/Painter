using Painter.Persistance;
using Painter.TUI;

namespace Painter;

class Program {
    static void Main(string[] args) {
        Settings s = new Settings();
        PreviousSession.Load();
        //Color.Names = s.OwnedPaints.ToArray();
        new PainterApp(s);
    }
}