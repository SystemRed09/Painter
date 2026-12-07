using Painter.Persistance;
using Terminal.Gui.ViewBase;
using col = Painter.PaintSolver.Color;

namespace Painter.TUI;

public class PaintSelectorPanel : WindowWidget {
    private Settings? _settings;

    private static readonly int SettingsPerLine = 19;
    protected override void _initComponents() {
        if (_settings == null) { return; }

        for (int i = 0; i < col.AllNames.Length / SettingsPerLine + 1; i++) {
            _createColumn(i, i * SettingsPerLine, Math.Min((i + 1) * SettingsPerLine, col.AllNames.Length));
        }
    }

    private void _createColumn(int colNumber, int start, int stop) {

        string[] names = col.AllNames[start..stop];
        if (names.Length < 1) { return; }
        List<AvailabilityToggle> t = new();
        
        foreach (string name in names) {
            t.Add(new AvailabilityToggle(updateSettings) {
                Text = name,
                Value = _settings!.OwnedPaints.Contains(name),
            });
        }
        t[0].X = Pos.Absolute(colNumber * 30); // First element
        Add(t[0]);
        for (int i = 1; i < names.Length; i++) {
            t[i].X = Pos.Absolute(colNumber * 30);
            t[i].Y = Pos.Bottom(t[i - 1]); // All other elements
            Add(t[i]);
        }
    }

    private void updateSettings(string label, bool value) {
        if (_settings == null) { return; }
        if (!value && _settings!.OwnedPaints.Contains(label)) { _settings.RemovePaint(label); }
        if (value || !_settings!.OwnedPaints.Contains(label)) { _settings.AddPaint(label); }

        col.Names = _settings.OwnedPaints.ToArray();
    }
    
    public void Save() => _settings.Save();

    public PaintSelectorPanel(Settings settings) : base() {
        _settings = settings;
        _initComponents(); // Double call to get settings
    }
}