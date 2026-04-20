using AeroLab.App.Services;
using Avalonia.Controls;

namespace AeroLab.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        AppFileDialogs.MainWindow = this;
    }
}
