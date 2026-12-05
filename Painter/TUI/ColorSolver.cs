using System.Drawing;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Color = Terminal.Gui.Drawing.Color;
namespace Painter.TUI;

public class ColorSolver : Window {
    public ColorPicker Picker =  new ColorPicker();
    
    public ImageView ColorPreview = new ImageView();

    public int ColorValue {
        get {
            Color? c =  Picker.Value;
            if (c is null) { return 0; }
            return (int)((int)c.Value.R * Math.Pow(256, 2) + (int)c.Value.G * 256 + (int)c.Value.B);
        }
    }

    private static readonly uint PreviewSize = 256;
    private static Color[,] _generateColorPreview(Color rgb) {
        Color[,] c = new Color[PreviewSize, PreviewSize];
        for (int i=0; i<PreviewSize - 1; i++) {
            for (int j = 0; j <PreviewSize - 1; j++) {
                c[i, j] = rgb;
            }
        }
        return c;
    }

    private void _initComponents() {
        Label targetLabel = new Label() { Text = "Target: ", Y = Pos.Absolute(0) };
        Add(targetLabel);
        
        Picker.Y = Pos.Bottom(targetLabel);
        Picker.ValueChanged += (s, e) => {
            ColorPreview.Image = _generateColorPreview((Color)Picker.Value!);
        };
        Add(Picker);

        Line line1 = new Line() { Y = Pos.Bottom(Picker) };
        Add(line1);
        
        ColorPreview.Y = Pos.Bottom(line1);
        ColorPreview.Image = _generateColorPreview(Color.White);
        ColorPreview.UseRasterGraphics = false;
        ColorPreview.Height = new DimAbsolute(11);
        ColorPreview.Width = new DimFill(0);
        Add(ColorPreview);

        Line line2 = new Line() { Y = Pos.Bottom(ColorPreview) };
        Add(line2);
        
        RangeSelector stepSelector = new RangeSelector(1, 10, 3) { Y = Pos.Bottom(line2) };
        Add(stepSelector);
    }

    public ColorSolver(): base() {
        _initComponents();
        X = Pos.Absolute(0);
        Width = Dim.Absolute(25);
    }
}