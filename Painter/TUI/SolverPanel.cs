using Painter.Persistance;
using Painter.Shared;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Painter.TUI;

public class SolverPanel : Window {
    private List<ColorSolver> _solvers;
    
    private void _initComponents() {
        _solvers = new List<ColorSolver>();
        foreach (var solver in _solvers) {
            Add(solver); }

        _addButton();
    }
    
    public void RemoveWindow(int index) {
        RemoveAll();
        _solvers.RemoveAt(index);
        if (_solvers.Count == 0) { _addButton(); return; }
        for (int i = 0; i < _solvers.Count; i++) {
            _solvers[i].myIndex = i;
        }
        _solvers[0].X = Pos.Absolute(0);
        Add(_solvers[0]);
        if (_solvers.Count > 1) {
            for (int i = 1; i < _solvers.Count; i++) {
                _solvers[i].X = Pos.Right(_solvers[i - 1]);
                Add(_solvers[i]);
            }
        }
        _addButton();
    }

    private void _addButton() {
        Button addSolverButton = new Button() {
            X = Pos.Percent(95),
            Y = Pos.Absolute(0),
            Width = Dim.Absolute(4),
            Height = Dim.Absolute(2),
            Text = "+"
        };
        addSolverButton.Accepted += (sender, args) => {
            AddWindow();
        };
        Add(addSolverButton);
    }

    private void AddWindow() {
        if (_solvers.Count > 4) { return; }
        ColorSolver s = new ColorSolver(RemoveWindow, _solvers.Count);
        s.X = _solvers.Count > 0 ? Pos.Right(_solvers.Last()) : Pos.Absolute(0);
        _solvers.Add(s);
        Add(s);
    }

    public SolverPanel() : base() {
        _solvers = new();
        if (!(PreviousSession.SessionColorOptions is null) && 
            PreviousSession.SessionColorOptions.Count > 0) {
            foreach (StoredColor c in PreviousSession.SessionColorOptions) {
                ColorSolver cs = new ColorSolver(RemoveWindow, _solvers.Count);
                cs.SetParams(c);
                cs.SolvePanel();
                _solvers.Add(cs);
                Add(cs);
            }
        }
        Border.LineStyle = LineStyle.None;
        _initComponents();
    }

    private List<StoredColor> _getStoredColors() {
        List<StoredColor> sto = new();
        foreach (ColorSolver c in _solvers) {
            sto.Add(c.StoredColor);
        }
        return sto;
    }
    
    public void Save() => PreviousSession.Save(_getStoredColors());
}