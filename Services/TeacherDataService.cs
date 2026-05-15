using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using SalaryManager.Models;

namespace SalaryManager.Services
{
    public class TeacherDataService
    {
        private readonly string _dataFile;
        private readonly JsonSerializerOptions _jsonOptions;

        public TeacherDataService(string? dataFile = null)
        {
            _dataFile = dataFile ?? Path.Combine(
                Directory.GetCurrentDirectory(),
                "teachers.json"
            );
            
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };

            // Ensure directory exists
            var directory = Path.GetDirectoryName(_dataFile);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public async Task<List<Teacher>> LoadAsync()
        {
            try
            {
                if (!File.Exists(_dataFile))
                {
                    return new List<Teacher>();
                }

                var json = await File.ReadAllTextAsync(_dataFile);
                
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Teacher>();
                }

                var teachers = JsonSerializer.Deserialize<List<Teacher>>(json, _jsonOptions);
                return teachers ?? new List<Teacher>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load teachers data: {ex.Message}", ex);
            }
        }

        public async Task SaveAsync(IEnumerable<Teacher> teachers)
        {
            try
            {
                if (teachers == null)
                {
                    throw new ArgumentNullException(nameof(teachers));
                }

                var json = JsonSerializer.Serialize(teachers, _jsonOptions);
                
                // Create backup of existing file if it exists
                if (File.Exists(_dataFile))
                {
                    var backupFile = _dataFile + ".backup";
                    File.Copy(_dataFile, backupFile, true);
                }

                await File.WriteAllTextAsync(_dataFile, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save teachers data: {ex.Message}", ex);
            }
        }

        public List<Teacher> Load()
        {
            return LoadAsync().GetAwaiter().GetResult();
        }

        public void Save(IEnumerable<Teacher> teachers)
        {
            SaveAsync(teachers).GetAwaiter().GetResult();
        }

        public string GetDataFilePath() => _dataFile;
        
        public bool DataFileExists() => File.Exists(_dataFile);
        
        public async Task<bool> CreateBackupAsync()
        {
            try
            {
                if (!File.Exists(_dataFile))
                    return false;

                var backupFile = _dataFile.Replace(".json", $"_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                await Task.Run(() => File.Copy(_dataFile, backupFile));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
