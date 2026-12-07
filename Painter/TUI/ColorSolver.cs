using System.Drawing;
using Painter.PaintSolver;
using Painter.Shared;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Color = Terminal.Gui.Drawing.Color;
namespace Painter.TUI;

public class ColorSolver : WindowWidget {
    private RemoveColorSolverAtIndex removeWindow;
    private int _myIndex;
    public int myIndex {
        get => _myIndex;
        set {
            _myIndex = value;
            if (_title == null) { return; }
            _title.Text = $"Solver {_myIndex + 1}";
        }
    }

    public ColorPicker Picker =  new ColorPicker();
    
    public ImageView ColorPreview = new ImageView();
    
    public ImageView OutColorPreview = new ImageView();
    private RangeSelector _stepSelector;
    private RangeSelector _subStepSelector;
    private RangeSelector _accuracySelector;
    private StepsDescriber _description;
    private Label? _title;
    
    public StoredColor StoredColor {get; private set;}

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

    protected override void _initComponents() {
        _title = new Label() {
            Y = Pos.Absolute(0), X = Pos.Center(),
            Width = Dim.Absolute(9), Height = Dim.Absolute(2), Text = $"Solver {myIndex + 1}"
        };
        Add(_title!);
        
        Button removeMe = new Button() {
            Y = Pos.Absolute(0),
            X = Pos.AnchorEnd(),
            Width = Dim.Absolute(4),
            Height = Dim.Absolute(2),
            Text = "-"
        };
        removeMe.Accepted += (s, e) => { removeWindow(myIndex); };
        Add(removeMe);
        
        Label targetLabel = new Label() { Text = "Target:", Y = Pos.Bottom(removeMe) };
        Add(targetLabel);
        
        Picker.Y = Pos.Bottom(targetLabel);
        Picker.ValueChanged += (s, e) => {
            ColorPreview.Image = _generateColorPreview((Color)Picker.Value!);
        };
        Add(Picker);

        Line line1 = new Line() { Y = Pos.Bottom(Picker) };
        Add(line1);
        
        ColorPreview = new ImageView() {
            Y = Pos.Bottom(line1),
            Width = new DimFill(0),
            Height = new  DimAbsolute(13),
            Image = _generateColorPreview(Color.Black)
        };
        Add(ColorPreview);

        Line line2 = new Line() { Y = Pos.Bottom(ColorPreview) };
        Add(line2);

        Label stepLabel = new Label() { Text = "Number of Steps:", Y = Pos.Bottom(line2) };
        Add(stepLabel);
        
        _stepSelector = new RangeSelector(1, 10, 3) {
            Y = Pos.Bottom(stepLabel), 
            X = Pos.Center(),
            Margin = { Thickness = new Thickness(0, 0, 0, 1)}
        };
        Add(_stepSelector);
        
        Label subStepLabel = new Label() { Text = "Sub-Steps:", Y = Pos.Bottom(_stepSelector) };
        Add(subStepLabel);

        _subStepSelector = new RangeSelector(1, 10, 5) {
            Y = Pos.Bottom(subStepLabel),
            X = Pos.Center(),
            Margin = { Thickness = new Thickness(0, 0, 0, 1) }
        };
        Add(_subStepSelector);
        
        Label accuracyLabel = new Label() { Text = "Accuracy(%):", Y = Pos.Bottom(_subStepSelector) };
        Add(accuracyLabel);

        _accuracySelector = new RangeSelector(1, 10, 5) {
            Y = Pos.Bottom(accuracyLabel),
            X = Pos.Center(),
            Margin = { Thickness = new Thickness(0, 0, 0, 1) }
        };
        Add(_accuracySelector);

        Button solveButton = new Button() {
            Y = Pos.Bottom(_accuracySelector),
            X = Pos.Center(),
            Width = new DimFill(0),
            Text = "Solve"
        };

        _description = new StepsDescriber() {
            Width = Dim.Fill(0),
            Height = Dim.Absolute(5),
        };
        solveButton.Accepted += (s, e) => {
            SolvePanel();
        };
        Add(solveButton);
        
        Line line3 = new Line() { Y = Pos.Bottom(solveButton) };
        Add(line3);
        
        Label stepsLabel = new Label() {Y = Pos.Bottom(line3), X = Pos.Absolute(3), Text="Steps:" };
        Add(stepsLabel);
        
        _description.Y = Pos.Bottom(stepsLabel);
        _description.X = Pos.Absolute(2);
        Add(_description);

        OutColorPreview.Width = Dim.Absolute(2);
        OutColorPreview.Height = Dim.Fill();
        OutColorPreview.Y = Pos.Bottom(line3);
        OutColorPreview.Image = _generateColorPreview(Color.None);
        Add(OutColorPreview);
    }

    public ColorSolver(RemoveColorSolverAtIndex rm, int ind): base() {
        Border.LineStyle = LineStyle.Single;
        removeWindow = rm;
        myIndex = ind;
        X = Pos.Absolute(0);
        Width = Dim.Absolute(30);
    }

    public void SetParams(StoredColor parms) {
        Picker.SelectedColor = new Color((int)parms.X, (int)parms.Y, (int)parms.Z);
        _stepSelector.Value = parms.Steps;
        _subStepSelector.Value = parms.SubSteps;
        _accuracySelector.Value = (int)(parms.Accuracy * 100);
        ColorPreview.Image = _generateColorPreview((Color)Picker.Value!);
    }

    public void SolvePanel() {
        (List<Step>, Vector3) pkg = new Solver() {
            Target = Vector3.FromHex(ColorValue),
            Steps = _stepSelector.Value,
            SubSteps = _subStepSelector.Value,
            Accuracy = (double)_accuracySelector.Value / 100
        }.Solve();

        Vector3 t = Vector3.FromHex(ColorValue);
        StoredColor = new StoredColor() {
            X = t.X,
            Y = t.Y,
            Z = t.Z,
            Steps = _stepSelector.Value,
            SubSteps = _subStepSelector.Value,
            Accuracy = (double)_accuracySelector.Value / 100
        };
                
        _description.Update(pkg.Item1);
        if (pkg.Item2 is null) { return; }

        OutColorPreview.Image =
            _generateColorPreview(new Color((int)pkg.Item2!.X, (int)pkg.Item2.Y, (int)pkg.Item2.Z));
    }
}