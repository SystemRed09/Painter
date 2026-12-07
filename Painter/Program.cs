using Painter.PaintSolver;
using Painter.Persistance;
using Painter.TUI;

namespace Painter;

class Program {
    static void Main(string[] args) {
        if  (args.Length != 1) { 
            Console.Write("Resource Location required in args!");
            return; 
        }
        PreviousSession.rl = args[0];
        Settings.rl = args[0];
        PaintsDb.rl = args[0];
        
        Settings s = new Settings();
        PreviousSession.Load();
        new PainterApp(s);
    }
}