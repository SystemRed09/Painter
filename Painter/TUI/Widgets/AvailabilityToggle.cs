using Painter.Persistance;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Painter.TUI;

public class AvailabilityToggle : WindowWidget {
    TriggeredByToggle _triggeredByToggle;
    
    private bool _v;
    public bool Value {
        get => _v;
        set {
            _v = value;
            _checkbox!.Text = SVal;
            Border.LineStyle = _v ? LineStyle.Heavy : LineStyle.Dotted;
        }
    }

    private string _txt = "";
    public new string Text {
        private get => _txt;
        set {
            _txt = value;
            if (_label != null) { _label.Text = value; }
        }
    }

    private Label? _label;
    private Button? _checkbox;
    private string SVal => Value ? "✓" : "x";
    protected override void _initComponents() {
        _checkbox = new Button() { Text = SVal, 
            Margin = { Thickness = new Thickness(0, 0, 0, 0) } };
        _checkbox.Accepted += _checkboxClicked;
        Add(_checkbox);
        
        _label = new Label() { Text = Text, X = Pos.AnchorEnd(), 
            Y = Pos.Absolute(0), Margin = { Thickness = new Thickness(0, 0, 0, 0) } };
        Add(_label);
    }

    private void _checkboxClicked(object?  sender, EventArgs e) {
        Value = !Value;
        _checkbox!.Text = SVal;
        
        _triggeredByToggle(Text, Value);
    }

    public AvailabilityToggle(TriggeredByToggle observer) : base() {
        Border.LineStyle = LineStyle.Dotted;
        Margin.Thickness = new Thickness(0, 0, 0, 0);
        Width = Dim.Absolute(25);
        Height = Dim.Absolute(3);
        
        _triggeredByToggle = observer;
    }
}