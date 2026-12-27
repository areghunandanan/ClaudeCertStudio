using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Media;

namespace ClaudeCertStudio.Controls;

public partial class WhiteboardControl : UserControl
{
    public event EventHandler? CloseRequested;

    public WhiteboardControl()
    {
        InitializeComponent();
    }

    private void Close_Click(object sender, RoutedEventArgs e) => CloseRequested?.Invoke(this, EventArgs.Empty);

    private void DrawMode_Click(object sender, RoutedEventArgs e)
    {
        CanvasBoard.EditingMode = InkCanvasEditingMode.Ink;
        CanvasBoard.Visibility = Visibility.Visible;
        ScratchNotes.Visibility = Visibility.Collapsed;
        BtnDrawMode.Style = (Style)FindResource("Button.Soft");
        BtnTextMode.Style = (Style)FindResource("Button.Ghost");
    }

    private void TextMode_Click(object sender, RoutedEventArgs e)
    {
        CanvasBoard.Visibility = Visibility.Collapsed;
        ScratchNotes.Visibility = Visibility.Visible;
        BtnTextMode.Style = (Style)FindResource("Button.Soft");
        BtnDrawMode.Style = (Style)FindResource("Button.Ghost");
        ScratchNotes.Focus();
    }

    private void Eraser_Click(object sender, RoutedEventArgs e)
    {
        CanvasBoard.Visibility = Visibility.Visible;
        ScratchNotes.Visibility = Visibility.Collapsed;
        CanvasBoard.EditingMode = InkCanvasEditingMode.EraseByStroke;
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        if (ScratchNotes.Visibility == Visibility.Visible) ScratchNotes.Clear();
        else CanvasBoard.Strokes.Clear();
    }

    private void ColorInk_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string hex })
        {
            CanvasBoard.Visibility = Visibility.Visible;
            ScratchNotes.Visibility = Visibility.Collapsed;
            CanvasBoard.EditingMode = InkCanvasEditingMode.Ink;
            var color = (Color)ColorConverter.ConvertFromString(hex);
            CanvasBoard.DefaultDrawingAttributes = new DrawingAttributes
            {
                Color = color,
                Width = 2.6,
                Height = 2.6,
                FitToCurve = true
            };
        }
    }
}
