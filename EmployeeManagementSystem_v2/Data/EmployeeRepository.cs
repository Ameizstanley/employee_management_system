using System.Text.Json;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Data
{
    public class EmployeeRepository
    {
        private List<Employee> _employees = new();
        private readonly string _dataFilePath;
        private int _nextId = 1;

        public EmployeeRepository(string dataFilePath = "employees.json")
        {
            _dataFilePath = dataFilePath;
            LoadFromFile();
        }

        // ── CREATE ──────────────────────────────────────────────────────────
        public Employee Add(Employee employee)
        {
            employee.Id = _nextId++;
            _employees.Add(employee);
            SaveToFile();
            return employee;
        }

        // ── READ ────────────────────────────────────────────────────────────
        public IReadOnlyList<Employee> GetAll() => _employees.AsReadOnly();

        public Employee? GetById(int id) =>
            _employees.FirstOrDefault(e => e.Id == id);

        public List<Employee> Search(string query)
        {
            query = query.ToLowerInvariant();
            return _employees.Where(e =>
                e.FirstName.ToLower().Contains(query) ||
                e.LastName.ToLower().Contains(query) ||
                e.Email.ToLower().Contains(query) ||
                e.JobTitle.ToLower().Contains(query) ||
                e.Department.ToString().ToLower().Contains(query)
            ).ToList();
        }

        public List<Employee> GetByDepartment(Department dept) =>
            _employees.Where(e => e.Department == dept).ToList();

        public List<Employee> GetByStatus(EmploymentStatus status) =>
            _employees.Where(e => e.Status == status).ToList();

        // ── UPDATE ──────────────────────────────────────────────────────────
        public bool Update(Employee updated)
        {
            int index = _employees.FindIndex(e => e.Id == updated.Id);
            if (index == -1) return false;
            _employees[index] = updated;
            SaveToFile();
            return true;
        }

        // ── DELETE ──────────────────────────────────────────────────────────
        public bool Delete(int id)
        {
            int removed = _employees.RemoveAll(e => e.Id == id);
            if (removed > 0) SaveToFile();
            return removed > 0;
        }

        // ── STATS ───────────────────────────────────────────────────────────
        public int TotalCount => _employees.Count;
        public int ActiveCount => _employees.Count(e => e.Status == EmploymentStatus.Active);
        public decimal AverageSalary => _employees.Any() ? _employees.Average(e => e.Salary) : 0;

        public Dictionary<Department, int> CountByDepartment() =>
            _employees.GroupBy(e => e.Department)
                      .ToDictionary(g => g.Key, g => g.Count());

        // ── PERSISTENCE ─────────────────────────────────────────────────────
        private void SaveToFile()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_employees, options);
                File.WriteAllText(_dataFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [Warning] Could not save data: {ex.Message}");
            }
        }

        private void LoadFromFile()
        {
            try
            {
                if (!File.Exists(_dataFilePath)) return;
                string json = File.ReadAllText(_dataFilePath);
                _employees = JsonSerializer.Deserialize<List<Employee>>(json) ?? new();
                _nextId = _employees.Any() ? _employees.Max(e => e.Id) + 1 : 1;
            }
            catch
            {
                _employees = new List<Employee>();
            }
        }
    }
}
