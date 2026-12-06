using Painter.Persistance;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using col = Painter.PaintSolver.Color;

namespace Painter.TUI;

public class PaintSelectorPanel : Window {
    private Settings _settings;
    private void _initComponents() {
        Add(new FlagSelector() {
            Height = Dim.Fill(),
            Width = Dim.Percent(50),
            Y = Pos.Absolute(1),
            Labels = col.AllNames
        });
        Add(new FlagSelector() {
            Height = Dim.Fill(),
            Width = Dim.Percent(50),
            X = Pos.Percent(50),
        });
    }

    public PaintSelectorPanel(Settings settings) : base() {
        Border.LineStyle = LineStyle.None;
        _settings = settings;
        _initComponents();
    }
}