# Teacher Salary Manager

A desktop application for managing teacher salary information, built with Avalonia UI and .NET 8.0.

## Features

- **Teacher Management**: Add, edit, delete, and search teacher records
- **Salary Information**: Track basic salary, allowances, and deductions
- **Payment Processing**: Calculate and process salary payments for multiple months
- **Data Persistence**: All data stored in JSON format for easy backup and portability
- **Modern UI**: Clean, professional interface using Avalonia Fluent theme

## Technology Stack

- **Framework**: .NET 8.0
- **UI Framework**: Avalonia UI 11.3.2
- **MVVM Toolkit**: CommunityToolkit.Mvvm 8.2.1
- **Data Grid**: Avalonia.Controls.DataGrid
- **Theme**: Avalonia.Themes.Fluent

## Project Structure

```
SalaryManager/
├── Models/
│   ├── Teacher.cs          # Teacher data model
│   └── Payment.cs         # Payment record model
├── Services/
│   ├── TeacherDataService.cs    # Teacher data persistence
│   └── PaymentService.cs        # Payment processing
├── ViewModels/
│   ├── ViewModelBase.cs         # Base ViewModel
│   ├── MainWindowViewModel.cs   # Main window logic
│   └── RegistrationFormViewModel.cs
├── Views/
│   ├── MainWindow.axaml         # Main window UI
│   └── RegistrationForm.axaml   # Teacher registration form
├── App.axaml                    # Application configuration
├── App.axaml.cs                 # Application entry point
├── Program.cs                   # Application entry
└── SalaryManager.csproj         # Project file
```

## Prerequisites

- .NET 8.0 SDK
- A code editor (Visual Studio, Rider, or VS Code)

## Building the Project

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

## Usage

### Adding a Teacher

1. Click "Add New Teacher" in the sidebar
2. Fill in the teacher details in the registration form
3. Click "Submit" to save

### Managing Salaries

1. Select a teacher from the list
2. Modify salary information in the form fields
3. Click "Update" to save changes

### Processing Payments

1. Select a teacher from the list
2. Enter the number of months for payment
3. Click "Pay Salary" to process the payment

### Searching Teachers

Use the search functionality in the main window to find teachers by name, department, designation, or type.

## Data Storage

- Teacher data is stored in `teachers.json` in the application directory
- Payment history is stored in the user's local app data folder

## License

This project is for educational purposes.