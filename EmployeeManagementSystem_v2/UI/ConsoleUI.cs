using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.UI
{
    public static class ConsoleUI
    {
        // ── THEME COLORS ────────────────────────────────────────────────────
        private static readonly ConsoleColor Primary   = ConsoleColor.Cyan;
        private static readonly ConsoleColor Success   = ConsoleColor.Green;
        private static readonly ConsoleColor Warning   = ConsoleColor.Yellow;
        private static readonly ConsoleColor Error     = ConsoleColor.Red;
        private static readonly ConsoleColor Muted     = ConsoleColor.DarkGray;
        private static readonly ConsoleColor Highlight = ConsoleColor.White;

        // ── LAYOUT ──────────────────────────────────────────────────────────
        public static void PrintHeader(string title)
        {
            Console.Clear();
            Console.ForegroundColor = Primary;
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  {"Employee Management System",-56}║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║  {("▸ " + title),-56}║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void PrintSectionTitle(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = Primary;
            Console.WriteLine($"  ── {title} ──");
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = Success;
            Console.WriteLine($"\n  ✔  {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = Error;
            Console.WriteLine($"\n  ✖  {message}");
            Console.ResetColor();
        }

        public static void PrintWarning(string message)
        {
            Console.ForegroundColor = Warning;
            Console.WriteLine($"\n  ⚠  {message}");
            Console.ResetColor();
        }

        public static void PressAnyKey()
        {
            Console.ForegroundColor = Muted;
            Console.WriteLine("\n  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        // ── EMPLOYEE TABLE ───────────────────────────────────────────────────
        public static void PrintEmployeeTable(IEnumerable<Employee> employees)
        {
            var list = employees.ToList();
            if (!list.Any())
            {
                PrintWarning("No employees found.");
                return;
            }

            Console.ForegroundColor = Muted;
            Console.WriteLine($"\n  {"ID",-6} {"Name",-22} {"Title",-20} {"Department",-16} {"Status",-12} {"Salary",12}");
            Console.WriteLine($"  {new string('─', 92)}");
            Console.ResetColor();

            foreach (var emp in list)
            {
                Console.ForegroundColor = emp.Status == EmploymentStatus.Active ? Highlight : Muted;
                Console.WriteLine($"  {emp.Id,-6} {emp.FullName,-22} {emp.JobTitle,-20} {emp.Department,-16} {emp.Status,-12} {emp.Salary,12:C0}");
            }
            Console.ResetColor();
            Console.ForegroundColor = Muted;
            Console.WriteLine($"  {new string('─', 92)}");
            Console.WriteLine($"  Total: {list.Count} record(s)");
            Console.ResetColor();
        }

        public static void PrintEmployeeDetail(Employee emp)
        {
            Console.ForegroundColor = Primary;
            Console.WriteLine($"\n  ┌─────────────────────────────────────────────┐");
            Console.WriteLine($"  │  Employee Profile                           │");
            Console.WriteLine($"  └─────────────────────────────────────────────┘");
            Console.ResetColor();

            // GetSummary() fulfils the abstract contract declared in Person
            PrintField("Summary",      emp.GetSummary());
            PrintField("ID",           emp.Id.ToString("D4"));
            PrintField("Full Name",    emp.FullName);
            // Contact is a struct (value type) bundling email + phone
            PrintField("Contact",      emp.Contact.ToString());
            PrintField("Job Title",    emp.JobTitle);
            PrintField("Department",   emp.Department.ToString());
            PrintField("Salary",       emp.Salary.ToString("C2"));
            PrintField("Hire Date",    emp.HireDate.ToString("MMMM dd, yyyy"));
            PrintField("Years of Svc", emp.YearsOfService.ToString());
            PrintField("Status",       emp.Status.ToString());
        }

        private static void PrintField(string label, string value)
        {
            Console.ForegroundColor = Muted;
            Console.Write($"  {label,-14}: ");
            Console.ForegroundColor = Highlight;
            Console.WriteLine(value);
            Console.ResetColor();
        }

        // ── INPUT HELPERS ────────────────────────────────────────────────────
        public static string PromptString(string label, bool required = true, string? defaultVal = null)
        {
            while (true)
            {
                Console.ForegroundColor = Muted;
                string hint = defaultVal != null ? $" [{defaultVal}]" : (required ? " *" : "");
                Console.Write($"  {label}{hint}: ");
                Console.ForegroundColor = Highlight;
                string? input = Console.ReadLine()?.Trim();
                Console.ResetColor();

                if (string.IsNullOrWhiteSpace(input))
                {
                    if (defaultVal != null) return defaultVal;
                    if (!required) return string.Empty;
                    PrintError("This field is required.");
                    continue;
                }
                return input;
            }
        }

        public static int PromptInt(string label, int min = int.MinValue, int max = int.MaxValue, int? defaultVal = null)
        {
            while (true)
            {
                string hint = defaultVal.HasValue ? $" [{defaultVal}]" : "";
                Console.ForegroundColor = Muted;
                Console.Write($"  {label}{hint}: ");
                Console.ForegroundColor = Highlight;
                string? input = Console.ReadLine()?.Trim();
                Console.ResetColor();

                if (string.IsNullOrWhiteSpace(input) && defaultVal.HasValue)
                    return defaultVal.Value;

                if (int.TryParse(input, out int val) && val >= min && val <= max)
                    return val;

                PrintError($"Please enter a number between {min} and {max}.");
            }
        }

        public static decimal PromptDecimal(string label, decimal? defaultVal = null)
        {
            while (true)
            {
                string hint = defaultVal.HasValue ? $" [{defaultVal:C0}]" : " *";
                Console.ForegroundColor = Muted;
                Console.Write($"  {label}{hint}: ");
                Console.ForegroundColor = Highlight;
                string? input = Console.ReadLine()?.Trim();
                Console.ResetColor();

                if (string.IsNullOrWhiteSpace(input) && defaultVal.HasValue)
                    return defaultVal.Value;

                if (decimal.TryParse(input, out decimal val) && val >= 0)
                    return val;

                PrintError("Please enter a valid positive number.");
            }
        }

        public static DateTime PromptDate(string label, DateTime? defaultVal = null)
        {
            while (true)
            {
                string hint = defaultVal.HasValue ? $" [{defaultVal:yyyy-MM-dd}]" : " (yyyy-MM-dd)";
                Console.ForegroundColor = Muted;
                Console.Write($"  {label}{hint}: ");
                Console.ForegroundColor = Highlight;
                string? input = Console.ReadLine()?.Trim();
                Console.ResetColor();

                if (string.IsNullOrWhiteSpace(input) && defaultVal.HasValue)
                    return defaultVal.Value;

                if (DateTime.TryParse(input, out DateTime dt))
                    return dt;

                PrintError("Please enter a valid date (e.g. 2022-03-15).");
            }
        }

        public static T PromptEnum<T>(string label, T? defaultVal = null) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();
            Console.WriteLine();
            Console.ForegroundColor = Muted;
            Console.WriteLine($"  {label}:");
            for (int i = 0; i < values.Length; i++)
                Console.WriteLine($"    {i + 1}. {values[i]}");

            int def = defaultVal.HasValue ? Array.IndexOf(values, defaultVal.Value) + 1 : 0;
            int choice = PromptInt("  Choose", 1, values.Length, def > 0 ? def : null);
            return values[choice - 1];
        }

        public static bool Confirm(string message)
        {
            Console.ForegroundColor = Warning;
            Console.Write($"\n  {message} (y/n): ");
            Console.ForegroundColor = Highlight;
            string? input = Console.ReadLine()?.Trim().ToLower();
            Console.ResetColor();
            return input == "y" || input == "yes";
        }
    }
}
