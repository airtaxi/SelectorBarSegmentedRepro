using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;

namespace SelectorBarRepro;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // The first command-line argument, such as "1,1,0,0", replaces the padding set in XAML.
        var arguments = Environment.GetCommandLineArgs();
        if (arguments.Length > 1) ReproSelectorBar.Padding = (Thickness)XamlBindingHelper.ConvertValue(typeof(Thickness), arguments[1]);
    }
}
