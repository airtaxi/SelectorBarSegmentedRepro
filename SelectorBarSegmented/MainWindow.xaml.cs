using Microsoft.UI.Xaml;

namespace SelectorBarSegmentedRepro;

public sealed partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void OnScaleTextBlockLoaded(object sender, RoutedEventArgs e) => ScaleTextBlock.Text = $"Display scale: {ScaleTextBlock.XamlRoot.RasterizationScale:P0}";
}
