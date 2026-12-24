using Microsoft.UI.Xaml;

namespace SelectorBarRepro;

public partial class App : Application
{
    private Window? _window;

    public App()
    {
        InitializeComponent();

        // Records every Measure and Arrange call of a layout cycle in the debugger output and in crash dumps.
        DebugSettings.LayoutCycleTracingLevel = LayoutCycleTracingLevel.High;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }
}
