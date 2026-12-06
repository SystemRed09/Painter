using System.Text.Json;
using Painter.PaintSolver;
using Painter.Persistance;
using Painter.TUI;

namespace Painter;

class Program {
    static void Main(string[] args) {
        Settings s = new Settings();
        Color.Names = s.OwnedPaints.ToArray();
        new PainterApp(s);
    }
}