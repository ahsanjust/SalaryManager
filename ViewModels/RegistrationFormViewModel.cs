using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalaryManager.Models;
using SalaryManager.Services;

namespace SalaryManager.ViewModels
{
    public partial class RegistrationFormViewModel : ViewModelBase
    {
        private readonly TeacherDataService _dataService;

        [ObservableProperty]
        private string employeeId = string.Empty;

        [ObservableProperty]
        private string employeeName = string.Empty;

        [ObservableProperty]
        private string employeeType = string.Empty;

        [ObservableProperty]
        private string designation = string.Empty;

        [ObservableProperty]
        private string department = string.Empty;

        [ObservableProperty]
        private string basicSalary = string.Empty;

        [ObservableProperty]
        private string presentAddress = string.Empty;

        [ObservableProperty]
        private string permanentAddress = string.Empty;

        [ObservableProperty]
        private string phoneNumber = string.Empty;

        [ObservableProperty]
        private string gender = "Male";

        [ObservableProperty]
        private string statusMessage = string.Empty;

        [ObservableProperty]
        private bool isStatusError = false;

        public event Action? TeacherAdded;
        public event Action? CloseRequested;

        public RegistrationFormViewModel()
        {
            _dataService = new TeacherDataService();
            // Start with empty ID so user can enter their own
            EmployeeId = string.Empty;
        }

        [RelayCommand]
        private async Task SubmitAsync()
        {
            try
            {
                StatusMessage = string.Empty;
                IsStatusError = false;

                // Validate inputs
                if (!ValidateInputs(out var teacher, out var errors))
                {
                    StatusMessage = string.Join(", ", errors);
                    IsStatusError = true;
                    return;
                }

                // Load existing teachers
                var existingTeachers = await _dataService.LoadAsync();

                // Check if ID already exists
                if (existingTeachers.Any(t => t.Id == teacher.Id))
                {
                    StatusMessage = "Employee ID already exists. Please use a different ID.";
                    IsStatusError = true;
                    return;
                }

                // Add the new teacher
                existingTeachers.Add(teacher);

                // Save to file
                await _dataService.SaveAsync(existingTeachers);

                StatusMessage = $"Teacher '{teacher.Name}' added successfully!";
                IsStatusError = false;

                // Notify that a teacher was added
                TeacherAdded?.Invoke();

                // Clear the form
                ClearForm();

                // Close the window after a short delay
                await Task.Delay(1000);
                CloseRequested?.Invoke();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error adding teacher: {ex.Message}";
                IsStatusError = true;
            }
        }

        private bool ValidateInputs(out Teacher teacher, out List<string> errors)
        {
            teacher = null!;
            errors = new List<string>();

            // Validate required fields
            if (string.IsNullOrWhiteSpace(EmployeeId))
                errors.Add("Employee ID is required");
            if (string.IsNullOrWhiteSpace(EmployeeName))
                errors.Add("Employee Name is required");
            if (string.IsNullOrWhiteSpace(EmployeeType))
                errors.Add("Employee Type is required");
            if (string.IsNullOrWhiteSpace(Designation))
                errors.Add("Designation is required");
            if (string.IsNullOrWhiteSpace(Department))
                errors.Add("Department is required");
            if (string.IsNullOrWhiteSpace(BasicSalary))
                errors.Add("Basic Salary is required");

            // Validate salary is a number
            if (!decimal.TryParse(BasicSalary, out var salary) || salary < 0)
                errors.Add("Basic Salary must be a valid positive number");

            if (errors.Count > 0)
                return false;

            // Create teacher object
            teacher = new Teacher
            {
                Id = EmployeeId.Trim(),
                Name = EmployeeName.Trim(),
                EmployeeType = EmployeeType.Trim(),
                Designation = Designation.Trim(),
                Department = Department.Trim(),
                BasicSalary = salary,
                Allowances = 0, // Default to 0 for new teachers
                Deductions = 0, // Default to 0 for new teachers
                PermanentAddress = PermanentAddress?.Trim() ?? string.Empty,
                CurrentAddress = PresentAddress?.Trim() ?? string.Empty,
                Phone = PhoneNumber?.Trim() ?? string.Empty,
                Gender = Gender?.Trim() ?? "Male"
            };

            return true;
        }

        private void ClearForm()
        {
            EmployeeId = string.Empty;
            EmployeeName = string.Empty;
            EmployeeType = string.Empty;
            Designation = string.Empty;
            Department = string.Empty;
            BasicSalary = string.Empty;
            PresentAddress = string.Empty;
            PermanentAddress = string.Empty;
            PhoneNumber = string.Empty;
            Gender = "Male";
        }
    }
}
