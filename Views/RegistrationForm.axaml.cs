using Avalonia.Controls;
using SalaryManager.ViewModels;
using System.Linq;

namespace SalaryManager.Views
{
    public partial class RegistrationForm : Window
    {
        public RegistrationForm()
        {
            InitializeComponent();
            var viewModel = new RegistrationFormViewModel();
            DataContext = viewModel;
            
            // Handle Gender ComboBox selection properly
            GenderComboBox.SelectionChanged += (s, e) =>
            {
                if (GenderComboBox.SelectedItem is ComboBoxItem item && DataContext is RegistrationFormViewModel vm)
                {
                    vm.Gender = item.Content?.ToString() ?? "Male";
                }
            };
        }

        public RegistrationForm(RegistrationFormViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            
            // Handle Gender ComboBox selection properly
            GenderComboBox.SelectionChanged += (s, e) =>
            {
                if (GenderComboBox.SelectedItem is ComboBoxItem item && DataContext is RegistrationFormViewModel vm)
                {
                    vm.Gender = item.Content?.ToString() ?? "Male";
                }
            };
        }
    }
}

