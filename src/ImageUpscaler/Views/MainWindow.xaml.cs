using ImageUpscaler.ViewModels;

namespace ImageUpscaler.Views;

public partial class MainWindow
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
