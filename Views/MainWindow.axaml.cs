using Avalonia.Controls;
using SalaryManager.ViewModels;

namespace SalaryManager.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }
    }
}