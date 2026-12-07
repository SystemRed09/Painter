using System.Collections.ObjectModel;
using Painter.Persistance;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using col = Painter.PaintSolver.Color;

namespace Painter.TUI;

public class PaintSelectorPanel : WindowWidget {
    private Settings? _settings;
    protected override void _initComponents() {
        if (_settings == null) { return; }

        string[] names = col.AllNames;
        if (names.Length < 1) { return; }

        List<AvailabilityToggle> t = new();

        foreach (string name in names) {
            bool test = _nameMatches(name);
            t.Add(new AvailabilityToggle() {
                Text = name,
                Value = _settings.OwnedPaints.Contains(name),
            });
        }

        t[0].Y = Pos.Absolute(0); // First element
        Add(t[0]);
        for (int i = 1; i < names.Length; i++) {
            t[i].Y = Pos.Bottom(t[i - 1]); // All other elements
            Add(t[i]);
        }
    }

    private bool _nameMatches(string name) {
        foreach (string n in _settings.OwnedPaints) {
            if (n.Equals(name)) { return true; }
        }
        return false;
    }

    public PaintSelectorPanel(Settings settings) : base() {
        _settings = settings;
        _initComponents(); // Double call to get settings
    }
}