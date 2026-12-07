using System.Collections.ObjectModel;
using Painter.PaintSolver;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Color = Terminal.Gui.Drawing.Color;

namespace Painter.TUI;

public class StepsDescriber : WindowWidget {
    ListView<string> stepsList = new ListView<string>();

    public StepsDescriber(List<Step>? steps) : base() {
        Update(steps);
    }

    public StepsDescriber() : base() { Border.LineStyle = LineStyle.None; }

    public void Update(List<Step>? steps) {
        RemoveAll();
        if (steps == null || steps.Count == 0) {
            Add(new Label() { Text = "Enter a target and click\n\"Solve\"" });
            return;
        }
        
        ObservableCollection<string> collectionSteps = new();
        foreach (Step step in steps) {
            if (step.Percentage < 0.01) { continue; }
            collectionSteps.Add($"{step.Name}, {step.Percentage}");
        }

        stepsList = new ListView<string>() {
            Y = new PosAbsolute(0),
            Width = Dim.Fill(0),
            Height = Dim.Absolute(steps.Count)
        };
        stepsList.Source = new ListWrapper<string>(collectionSteps);
        Add(stepsList);

        
    }

    public string DoStuff3() => "Saule is neat";

    protected override void _initComponents() {
        Update(null);
    }
}