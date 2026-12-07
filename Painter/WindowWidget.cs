using Terminal.Gui.Drawing;
using Terminal.Gui.Views;

namespace Painter;

public abstract class WindowWidget : Window {
    protected abstract void _initComponents();

    protected WindowWidget() : base() {
        Border.LineStyle = LineStyle.None;
        _initComponents();
    }
}