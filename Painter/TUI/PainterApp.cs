using Painter.PaintSolver;
using Painter.Persistance;
using Terminal.Gui.App;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Painter.TUI;

public class PainterApp {
    private Window _window;
    private IApplication _app;
    private Settings _settings;
    
    private Window _cur;
    private Window _currentPanel {
        get;
        set {
            _window.Remove(_cur);
            _cur = value;
            _window.Add(_cur);
        }
    }

    private void _initComponents() {
        _window.Add(_currentPanel);
        _window.Add( new Shortcut() {
            Action = exit,
            Key = Key.Q,
            X = Pos.AnchorEnd(0),
            Y = Pos.AnchorEnd(0)
        } );
    }

    private void exit() {
        if (_currentPanel is SolverPanel solverPanel) {
            solverPanel.Save();
        }
        _app.RequestStop();
    }

    public PainterApp(Settings settings) {
        _app = Application.Create();
        _app.Init();
        _window = new Window() { Title = "PainterTUI" };
        _settings = settings;
        _currentPanel = new SolverPanel();
        _initComponents();
        _app.Run(_window);
    }
 }