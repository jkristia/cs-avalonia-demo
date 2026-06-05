using Avalonia.Controls;

namespace Nimbus.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Bring the window to the front on launch (helps when started from a terminal
        // or a freshly opened .app bundle).
        Opened += (_, _) =>
        {
            Activate();
            Topmost = true;
            Topmost = false;
        };
    }
}
