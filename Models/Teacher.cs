using System;
using System.ComponentModel.DataAnnotations;

namespace SalaryManager.Models
{
    public class Teacher
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Designation is required")]
        [StringLength(50, ErrorMessage = "Designation cannot exceed 50 characters")]
        public string Designation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        [StringLength(50, ErrorMessage = "Department cannot exceed 50 characters")]
        public string Department { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Basic Salary must be a positive number")]
        public decimal BasicSalary { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Allowances must be a positive number")]
        public decimal Allowances { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Deductions must be a positive number")]
        public decimal Deductions { get; set; }

        [Required(ErrorMessage = "Teacher Type is required")]
        [StringLength(30, ErrorMessage = "Teacher Type cannot exceed 30 characters")]
        public string EmployeeType { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Permanent Address cannot exceed 200 characters")]
        public string PermanentAddress { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Current Address cannot exceed 200 characters")]
        public string CurrentAddress { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(10, ErrorMessage = "Gender cannot exceed 10 characters")]
        public string Gender { get; set; } = string.Empty;

        // Computed property for convenience
        public decimal NetSalary => BasicSalary + Allowances - Deductions;

        public override string ToString()
        {
            return $"{Name} - {Designation} ({Department})";
        }
    }
}
