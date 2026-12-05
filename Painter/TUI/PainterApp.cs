using Terminal.Gui.App;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Painter.TUI;

public class PainterApp {
    private Window _window;
    private IApplication _app;

    private void _initComponents() {
        _window.Add( new ColorSolver() );
        
        _window.Add( new Shortcut() {
            Action = exit,
            Key = Key.Q,
            X = Pos.Absolute(0),
            Y = Pos.Absolute(0)
        } );
    }

    private void exit() {
        _app.RequestStop();
    }

    public PainterApp() {
        _app = Application.Create();
        _app.Init();
        _window = new Window() { Title = "PainterTUI" };
        _initComponents();
        _app.Run(_window);
    }
}