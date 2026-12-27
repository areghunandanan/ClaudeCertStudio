using System.Windows.Controls;
using ClaudeCertStudio.ViewModels;

namespace ClaudeCertStudio.Views;

public partial class ExamSimulatorView : UserControl
{
    public ExamSimulatorView()
    {
        InitializeComponent();
        WhiteboardOverlay.CloseRequested += (_, _) =>
        {
            if (DataContext is MainViewModel vm)
                vm.Simulator.IsWhiteboardOpen = false;
        };
    }
}
