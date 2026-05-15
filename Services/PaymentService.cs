using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using SalaryManager.Models;

namespace SalaryManager.Services
{
    public class PaymentService
    {
        private readonly string _paymentsFile;
        private readonly JsonSerializerOptions _jsonOptions;

        public PaymentService(string? paymentsFile = null)
        {
            _paymentsFile = paymentsFile ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TeacherSalaryManager",
                "payments.json"
            );
            
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            // Ensure directory exists
            var directory = Path.GetDirectoryName(_paymentsFile);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public async Task<List<Payment>> LoadPaymentsAsync()
        {
            try
            {
                if (!File.Exists(_paymentsFile))
                {
                    return new List<Payment>();
                }

                var json = await File.ReadAllTextAsync(_paymentsFile);
                
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Payment>();
                }

                var payments = JsonSerializer.Deserialize<List<Payment>>(json, _jsonOptions);
                return payments ?? new List<Payment>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load payments data: {ex.Message}", ex);
            }
        }

        public async Task SavePaymentAsync(Payment payment)
        {
            try
            {
                if (payment == null)
                {
                    throw new ArgumentNullException(nameof(payment));
                }

                var existingPayments = await LoadPaymentsAsync();
                existingPayments.Add(payment);

                var json = JsonSerializer.Serialize(existingPayments, _jsonOptions);
                await File.WriteAllTextAsync(_paymentsFile, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save payment data: {ex.Message}", ex);
            }
        }

        public async Task<List<Payment>> GetPaymentsByTeacherIdAsync(string teacherId)
        {
            try
            {
                var allPayments = await LoadPaymentsAsync();
                return allPayments.FindAll(p => p.TeacherId == teacherId);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get payments for teacher: {ex.Message}", ex);
            }
        }

        public Payment CalculatePayment(Teacher teacher, int numberOfMonths)
        {
            if (teacher == null)
                throw new ArgumentNullException(nameof(teacher));
            
            if (numberOfMonths < 1 || numberOfMonths > 12)
                throw new ArgumentOutOfRangeException(nameof(numberOfMonths), "Number of months must be between 1 and 12");

            var netSalaryPerMonth = teacher.NetSalary;
            var totalPayment = netSalaryPerMonth * numberOfMonths;

            var startDate = DateTime.Now;
            var endDate = startDate.AddMonths(numberOfMonths - 1);
            var paymentPeriod = numberOfMonths == 1 
                ? startDate.ToString("MMMM yyyy")
                : $"{startDate:MMMM yyyy} - {endDate:MMMM yyyy}";

            return new Payment
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.Name,
                Department = teacher.Department,
                Designation = teacher.Designation,
                NumberOfMonths = numberOfMonths,
                BasicSalary = teacher.BasicSalary,
                Allowances = teacher.Allowances,
                Deductions = teacher.Deductions,
                NetSalaryPerMonth = netSalaryPerMonth,
                TotalPayment = totalPayment,
                PaymentDate = DateTime.Now,
                PaymentPeriod = paymentPeriod
            };
        }

        public string GetPaymentsFilePath() => _paymentsFile;
        
        public bool PaymentsFileExists() => File.Exists(_paymentsFile);
    }
}
