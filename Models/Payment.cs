using System;
using System.ComponentModel.DataAnnotations;

namespace SalaryManager.Models
{
    public class Payment
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        [Required]
        public string TeacherId { get; set; } = string.Empty;
        
        [Required]
        public string TeacherName { get; set; } = string.Empty;
        
        [Required]
        public string Department { get; set; } = string.Empty;
        
        [Required]
        public string Designation { get; set; } = string.Empty;
        
        [Range(1, 12, ErrorMessage = "Number of months must be between 1 and 12")]
        public int NumberOfMonths { get; set; }
        
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalaryPerMonth { get; set; }
        public decimal TotalPayment { get; set; }
        
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        
        public string PaymentPeriod { get; set; } = string.Empty;
        
        public override string ToString()
        {
            return $"{TeacherName} - {NumberOfMonths} months - {TotalPayment:C} ({PaymentDate:yyyy-MM-dd})";
        }
    }
}
