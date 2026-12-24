using Microsoft.UI.Xaml;

namespace SelectorBarSegmentedRepro;

public partial class App : Application
{
    private Window? _window;

    public App()
    {
        InitializeComponent();
        UnhandledException += OnUnhandledException;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }

    // Writes the exception to crash.log next to the executable.
    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e) => File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "crash.log"), $"0x{e.Exception.HResult:X8} {e.Message}{Environment.NewLine}{e.Exception}");
}
