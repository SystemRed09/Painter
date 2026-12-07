using System.Collections.ObjectModel;
using Painter.Persistance;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Color = Painter.PaintSolver.Color;

namespace Painter.TUI;

public class PainterApp {
    private IApplication _app;
    
    private Window _window;

    private Dictionary<string, Window> _panels;
    private ListView _panelsSelector;
    private Window _panelHolder;
    private Window _cur;
    private Window CurrentPanel {
        set {
            _window.Remove(_cur);
            _cur = value;
            _cur.X = Pos.Right(_panelHolder);
            _window.Add(_cur);
        }
    }

    private void _initComponents() {
        _panelsSelector = new ListView() {
            Width = Dim.Fill(),
            Height = Dim.Fill(),
            Margin = {Thickness = new Thickness(0, 0, 0 ,0)},
            Source = new ListWrapper<string>(new ObservableCollection<string>(_panels.Keys))
        };
        _panelsSelector.ValueChanged += _changePanel;
        _panelHolder = new Window() {
            Width = Dim.Absolute(25),
            Margin = { Thickness = new Thickness(0, 1, 0, 1) }
        };
        _panelHolder.Add(_panelsSelector);
        _window.Add(_panelHolder);
        _window.Add( new Shortcut() {
            Action = exit,
            Key = Key.Q,
            X = Pos.AnchorEnd(0),
            Y = Pos.AnchorEnd(0)
        } );
    }

    private void _changePanel(object? sender, ValueChangedEventArgs<int?> e) {
        if (_panelsSelector.Value is null) { return; }
        CurrentPanel = _panels[_panels.Keys.ToArray()[(int)_panelsSelector.Value!]];
    }

    private void exit() {
        if (_panels["Main Menu"] is SolverPanel s) { s.Save(); }
        if (_panels["Settings"] is PaintSelectorPanel p) { p.Save(); }
        _app.RequestStop();
    }

    public PainterApp() {
        _app = Application.Create();
        _app.Init();
        PreviousSession.Load();
        _panels = new Dictionary<string, Window>();
        
        Settings s = new Settings();
        Color.Names = s.OwnedPaints.ToArray();
        
        _window = new Window() { Title = "PainterTUI" };
        _panels["Main Menu"] = new SolverPanel();
        _panels["Settings"] = new PaintSelectorPanel(s);
        
        _initComponents();
        
        CurrentPanel = _panels["Main Menu"];
        _app.Run(_window);
    }
 }