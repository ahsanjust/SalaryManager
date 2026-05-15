using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalaryManager.Models;
using SalaryManager.Services;

namespace SalaryManager.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly TeacherDataService _dataService;
    private readonly PaymentService _paymentService;
    private readonly List<Teacher> _allTeachers;

    [ObservableProperty]
    private ObservableCollection<Teacher> teachers = new();

    [ObservableProperty]
    private ObservableCollection<Payment> payments = new();

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string designation = string.Empty;

    [ObservableProperty]
    private string department = string.Empty;

    [ObservableProperty]
    private string teacherType = string.Empty;

    [ObservableProperty]
    private string basicSalary = string.Empty;

    [ObservableProperty]
    private string allowances = string.Empty;

    [ObservableProperty]
    private string deductions = string.Empty;

    [ObservableProperty]
    private string permanentAddress = string.Empty;

    [ObservableProperty]
    private string currentAddress = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string gender = string.Empty;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string searchByNameText = string.Empty;

    [ObservableProperty]
    private string statusMessage = "Ready";

    [ObservableProperty]
    private bool isStatusError = false;

    [ObservableProperty]
    private decimal totalNetSalary = 0;

    [ObservableProperty]
    private Teacher? selectedTeacher;

    [ObservableProperty]
    private Payment? selectedPayment;

    [ObservableProperty]
    private string validationErrors = string.Empty;

    [ObservableProperty]
    private int numberOfMonths = 1;

    [ObservableProperty]
    private decimal calculatedTotalPay = 0;

    [ObservableProperty]
    private Teacher? foundTeacher;

    [ObservableProperty]
    private bool isPaymentSectionVisible = false;

    public MainWindowViewModel()
    {
        _dataService = new TeacherDataService();
        _paymentService = new PaymentService();
        _allTeachers = new List<Teacher>();
        
        _ = LoadTeachersAsync();
        _ = LoadPaymentsAsync();
    }

    [RelayCommand]
    private void ShowAddTeacherDialog()
    {
        try
        {
            var registrationViewModel = new RegistrationFormViewModel();
            var registrationForm = new Views.RegistrationForm(registrationViewModel);
            
            // Subscribe to events
            registrationViewModel.TeacherAdded += async () =>
            {
                await RefreshAsync();
            };
            
            registrationViewModel.CloseRequested += () =>
            {
                registrationForm.Close();
            };
            
            // Show the window
            registrationForm.Show();
        }
        catch (Exception ex)
        {
            SetStatus($"Error opening registration form: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private void ShowAddSalaryDialog()
    {
        // This will be handled by dialog in the code-behind or separate dialog window
        // For now, just show a status message
        SetStatus("Add Salary dialog - to be implemented", false);
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            await LoadTeachersAsync();
            await LoadPaymentsAsync();
            SetStatus("Data refreshed successfully", false);
        }
        catch (Exception ex)
        {
            SetStatus($"Error refreshing data: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private void ShowPaySalaryDialog()
    {
        if (SelectedTeacher == null)
        {
            SetStatus("Please select a teacher to pay salary", true);
            return;
        }
        
        // This will be handled by dialog in the code-behind or separate dialog window
        // For now, just show a status message
        SetStatus($"Pay Salary dialog for {SelectedTeacher.Name} - to be implemented", false);
    }

    [RelayCommand]
    private async Task AddTeacherAsync()
    {
        try
        {
            ValidationErrors = string.Empty;
            
            if (!ValidateInputs(out var teacher, out var errors))
            {
                ValidationErrors = string.Join("\n", errors);
                SetStatus("Please fix validation errors", true);
                return;
            }

            // Add only to the list - no editing/deleting allowed
            Teachers.Add(teacher);
            _allTeachers.Add(teacher);
            
            await _dataService.SaveAsync(_allTeachers);
            
            ClearInputs();
            CalculateTotal();
            SetStatus($"Teacher '{teacher.Name}' added successfully", false);
        }
        catch (Exception ex)
        {
            SetStatus($"Error adding teacher: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private void SearchByName()
    {
        try
        {
            var searchName = SearchByNameText?.Trim();
            if (string.IsNullOrEmpty(searchName))
            {
                FoundTeacher = null;
                SetStatus("Please enter a name to search", true);
                return;
            }

            var teacher = _allTeachers.FirstOrDefault(t => 
                t.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase));

            if (teacher != null)
            {
                FoundTeacher = teacher;
                SetStatus($"Found teacher: {teacher.Name}", false);
            }
            else
            {
                FoundTeacher = null;
                SetStatus($"No teacher found with name containing '{searchName}'", true);
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Error searching: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private void CalculatePayment()
    {
        try
        {
            if (SelectedTeacher == null)
            {
                SetStatus("Please select a teacher to calculate payment", true);
                return;
            }

            if (NumberOfMonths < 1 || NumberOfMonths > 12)
            {
                SetStatus("Number of months must be between 1 and 12", true);
                return;
            }

            var payment = _paymentService.CalculatePayment(SelectedTeacher, NumberOfMonths);
            CalculatedTotalPay = payment.TotalPayment;
            IsPaymentSectionVisible = true;
            
            SetStatus($"Calculated payment for {SelectedTeacher.Name}: {payment.TotalPayment:C} for {NumberOfMonths} month(s)", false);
        }
        catch (Exception ex)
        {
            SetStatus($"Error calculating payment: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private async Task ProcessPaymentAsync()
    {
        try
        {
            if (SelectedTeacher == null)
            {
                SetStatus("Please select a teacher to process payment", true);
                return;
            }

            if (NumberOfMonths < 1 || NumberOfMonths > 12)
            {
                SetStatus("Number of months must be between 1 and 12", true);
                return;
            }

            var payment = _paymentService.CalculatePayment(SelectedTeacher, NumberOfMonths);
            await _paymentService.SavePaymentAsync(payment);
            
            // Refresh payments list
            await LoadPaymentsAsync();
            
            SetStatus($"Payment processed for {SelectedTeacher.Name}: {payment.TotalPayment:C} for {NumberOfMonths} month(s)", false);
            
            // Reset payment section
            IsPaymentSectionVisible = false;
            NumberOfMonths = 1;
            CalculatedTotalPay = 0;
        }
        catch (Exception ex)
        {
            SetStatus($"Error processing payment: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private async Task LoadPaymentsAsync()
    {
        try
        {
            var loadedPayments = await _paymentService.LoadPaymentsAsync();
            
            Payments.Clear();
            foreach (var payment in loadedPayments.OrderByDescending(p => p.PaymentDate))
            {
                Payments.Add(payment);
            }
            
            SetStatus($"Loaded {loadedPayments.Count} payment record(s)", false);
        }
        catch (Exception ex)
        {
            SetStatus($"Error loading payments: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private async Task UpdateTeacherAsync()
    {
        try
        {
            if (SelectedTeacher == null)
            {
                SetStatus("No teacher selected for update", true);
                return;
            }

            ValidationErrors = string.Empty;
            
            if (!ValidateInputs(out var updatedTeacher, out var errors))
            {
                ValidationErrors = string.Join("\n", errors);
                SetStatus("Please fix validation errors", true);
                return;
            }

            var index = _allTeachers.FindIndex(t => t == SelectedTeacher);
            if (index >= 0)
            {
                _allTeachers[index] = updatedTeacher;
                
                var teacherIndex = Teachers.IndexOf(SelectedTeacher);
                if (teacherIndex >= 0)
                {
                    Teachers[teacherIndex] = updatedTeacher;
                }

                await _dataService.SaveAsync(_allTeachers);
                
                ClearInputs();
                SelectedTeacher = null;
                CalculateTotal();
                SetStatus($"Teacher '{updatedTeacher.Name}' updated successfully", false);
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Error updating teacher: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private async Task DeleteTeacherAsync()
    {
        try
        {
            if (SelectedTeacher == null)
            {
                SetStatus("No teacher selected for deletion", true);
                return;
            }

            var teacherName = SelectedTeacher.Name;
            Teachers.Remove(SelectedTeacher);
            _allTeachers.Remove(SelectedTeacher);
            
            await _dataService.SaveAsync(_allTeachers);
            
            ClearInputs();
            SelectedTeacher = null;
            CalculateTotal();
            SetStatus($"Teacher '{teacherName}' deleted successfully", false);
        }
        catch (Exception ex)
        {
            SetStatus($"Error deleting teacher: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private void SearchTeachers()
    {
        try
        {
            var term = SearchText?.Trim() ?? string.Empty;
            var filtered = string.IsNullOrEmpty(term)
                ? _allTeachers
                : _allTeachers.Where(t => 
                    t.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    t.Department.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    t.Designation.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    t.EmployeeType.Contains(term, StringComparison.OrdinalIgnoreCase)
                ).ToList();

            Teachers.Clear();
            foreach (var teacher in filtered)
            {
                Teachers.Add(teacher);
            }

            CalculateTotal();
            SetStatus($"Found {filtered.Count} teacher(s)", false);
        }
        catch (Exception ex)
        {
            SetStatus($"Error searching: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private void ShowAllTeachers()
    {
        try
        {
            SearchText = string.Empty;
            Teachers.Clear();
            foreach (var teacher in _allTeachers)
            {
                Teachers.Add(teacher);
            }
            CalculateTotal();
            SetStatus($"Showing all {_allTeachers.Count} teacher(s)", false);
        }
        catch (Exception ex)
        {
            SetStatus($"Error showing all teachers: {ex.Message}", true);
        }
    }

    [RelayCommand]
    private void ClearInputs()
    {
        Name = string.Empty;
        Designation = string.Empty;
        Department = string.Empty;
        TeacherType = string.Empty;
        BasicSalary = string.Empty;
        Allowances = string.Empty;
        Deductions = string.Empty;
        PermanentAddress = string.Empty;
        CurrentAddress = string.Empty;
        Phone = string.Empty;
        Gender = string.Empty;
        ValidationErrors = string.Empty;
        SelectedTeacher = null;
    }

    [RelayCommand]
    private async Task ExportDataAsync()
    {
        try
        {
            var backup = await _dataService.CreateBackupAsync();
            if (backup)
            {
                SetStatus("Data exported successfully", false);
            }
            else
            {
                SetStatus("Failed to export data", true);
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Error exporting data: {ex.Message}", true);
        }
    }

    partial void OnSelectedTeacherChanged(Teacher? value)
    {
        if (value != null)
        {
            Name = value.Name;
            Designation = value.Designation;
            Department = value.Department;
            TeacherType = value.EmployeeType;
            BasicSalary = value.BasicSalary.ToString();
            Allowances = value.Allowances.ToString();
            Deductions = value.Deductions.ToString();
            PermanentAddress = value.PermanentAddress;
            CurrentAddress = value.CurrentAddress;
            ValidationErrors = string.Empty;
        }
    }

    private async Task LoadTeachersAsync()
    {
        try
        {
            SetStatus("Loading teachers...", false);
            var loadedTeachers = await _dataService.LoadAsync();
            
            // Clear and reload the internal list
            _allTeachers.Clear();
            _allTeachers.AddRange(loadedTeachers);
            
            // Clear and reload the observable collection
            Teachers.Clear();
            foreach (var teacher in loadedTeachers.OrderBy(t => t.Name))
            {
                Teachers.Add(teacher);
            }
            
            CalculateTotal();
            SetStatus($"Loaded {loadedTeachers.Count} teacher(s)", false);
        }
        catch (Exception ex)
        {
            SetStatus($"Error loading teachers: {ex.Message}", true);
        }
    }

    private bool ValidateInputs(out Teacher teacher, out List<string> errors)
    {
        teacher = null!;
        errors = new List<string>();

        if (string.IsNullOrWhiteSpace(Name))
            errors.Add("Name is required");
        if (string.IsNullOrWhiteSpace(Designation))
            errors.Add("Designation is required");
        if (string.IsNullOrWhiteSpace(Department))
            errors.Add("Department is required");
        if (string.IsNullOrWhiteSpace(TeacherType))
            errors.Add("Teacher Type is required");

        if (!decimal.TryParse(BasicSalary, out var basic) || basic < 0)
            errors.Add("Basic Salary must be a valid positive number");
        if (!decimal.TryParse(Allowances, out var allowances) || allowances < 0)
            errors.Add("Allowances must be a valid positive number");
        if (!decimal.TryParse(Deductions, out var deductions) || deductions < 0)
            errors.Add("Deductions must be a valid positive number");

        if (errors.Count > 0)
            return false;

        teacher = new Teacher
        {
            Name = Name.Trim(),
            Designation = Designation.Trim(),
            Department = Department.Trim(),
            EmployeeType = TeacherType.Trim(),
            BasicSalary = basic,
            Allowances = allowances,
            Deductions = deductions,
            PermanentAddress = PermanentAddress?.Trim() ?? string.Empty,
            CurrentAddress = CurrentAddress?.Trim() ?? string.Empty,
            Phone = Phone?.Trim() ?? string.Empty,
            Gender = Gender?.Trim() ?? string.Empty
        };

        return true;
    }

    private void CalculateTotal()
    {
        TotalNetSalary = Teachers.Sum(t => t.NetSalary);
    }

    private void SetStatus(string message, bool isError)
    {
        StatusMessage = message;
        IsStatusError = isError;
    }
}
