using Terminal.Gui.Views;

namespace Painter.TUI;

public class RangeSelector : LinearSelector<int> {
    public RangeSelector(int min, int max, int start) : base(_genRange(min, max)) {
        SelectedIndex = start - 1;
    }

    private static List<int> _genRange(int min, int max) {
        List<int> l = new();
        for (int i = min; i < max; i++) {
            l.Add(i);
        }
        return l;
    }
}