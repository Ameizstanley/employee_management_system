using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.UI;

namespace EmployeeManagementSystem
{
    public class App
    {
        private readonly EmployeeRepository _repo;

        public App()
        {
            _repo = new EmployeeRepository("employees.json");
        }

        // ── ENTRY POINT ─────────────────────────────────────────────────────
        public void Run()
        {
            SeedDemoData();

            while (true)
            {
                ConsoleUI.PrintHeader("Main Menu");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"  {_repo.TotalCount} employee(s) on record  |  {_repo.ActiveCount} active\n");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("  1.  Add New Employee");
                Console.WriteLine("  2.  View All Employees");
                Console.WriteLine("  3.  Search Employees");
                Console.WriteLine("  4.  Edit Employee");
                Console.WriteLine("  5.  Delete Employee");
                Console.WriteLine("  6.  View Employee Profile");
                Console.WriteLine("  7.  Filter by Department");
                Console.WriteLine("  8.  Filter by Status");
                Console.WriteLine("  9.  Dashboard / Statistics");
                Console.WriteLine("  0.  Exit");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("\n  Your choice: ");
                Console.ForegroundColor = ConsoleColor.White;
                string? choice = Console.ReadLine()?.Trim();
                Console.ResetColor();

                switch (choice)
                {
                    case "1": AddEmployee(); break;
                    case "2": ViewAllEmployees(); break;
                    case "3": SearchEmployees(); break;
                    case "4": EditEmployee(); break;
                    case "5": DeleteEmployee(); break;
                    case "6": ViewProfile(); break;
                    case "7": FilterByDepartment(); break;
                    case "8": FilterByStatus(); break;
                    case "9": Dashboard(); break;
                    case "0":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("\n  Goodbye!\n");
                        Console.ResetColor();
                        return;
                    default:
                        ConsoleUI.PrintError("Invalid choice. Please try again.");
                        ConsoleUI.PressAnyKey();
                        break;
                }
            }
        }

        // ── ADD EMPLOYEE ────────────────────────────────────────────────────
        private void AddEmployee()
        {
            ConsoleUI.PrintHeader("Add New Employee");

            var emp = new Employee
            {
                FirstName  = ConsoleUI.PromptString("First Name"),
                LastName   = ConsoleUI.PromptString("Last Name"),
                Email      = ConsoleUI.PromptString("Email"),
                PhoneNumber= ConsoleUI.PromptString("Phone Number", required: false),
                JobTitle   = ConsoleUI.PromptString("Job Title"),
                Department = ConsoleUI.PromptEnum<Department>("Department"),
                Salary     = ConsoleUI.PromptDecimal("Salary (USD)"),
                HireDate   = ConsoleUI.PromptDate("Hire Date", DateTime.Today),
                Status     = EmploymentStatus.Active
            };

            _repo.Add(emp);
            ConsoleUI.PrintSuccess($"Employee '{emp.FullName}' added successfully with ID {emp.Id:D4}.");
            ConsoleUI.PressAnyKey();
        }

        // ── VIEW ALL ─────────────────────────────────────────────────────────
        private void ViewAllEmployees()
        {
            ConsoleUI.PrintHeader("All Employees");
            ConsoleUI.PrintEmployeeTable(_repo.GetAll());
            ConsoleUI.PressAnyKey();
        }

        // ── SEARCH ───────────────────────────────────────────────────────────
        private void SearchEmployees()
        {
            ConsoleUI.PrintHeader("Search Employees");
            string query = ConsoleUI.PromptString("Search (name / title / department / email)");
            var results = _repo.Search(query);
            ConsoleUI.PrintSectionTitle($"Results for \"{query}\"");
            ConsoleUI.PrintEmployeeTable(results);
            ConsoleUI.PressAnyKey();
        }

        // ── EDIT ─────────────────────────────────────────────────────────────
        private void EditEmployee()
        {
            ConsoleUI.PrintHeader("Edit Employee");

            int id = ConsoleUI.PromptInt("Enter Employee ID", 1);
            var emp = _repo.GetById(id);

            if (emp == null)
            {
                ConsoleUI.PrintError($"No employee found with ID {id}.");
                ConsoleUI.PressAnyKey();
                return;
            }

            ConsoleUI.PrintEmployeeDetail(emp);
            ConsoleUI.PrintSectionTitle("Edit Fields (press Enter to keep current value)");

            emp.FirstName   = ConsoleUI.PromptString("First Name",   defaultVal: emp.FirstName);
            emp.LastName    = ConsoleUI.PromptString("Last Name",    defaultVal: emp.LastName);
            emp.Email       = ConsoleUI.PromptString("Email",        defaultVal: emp.Email);
            emp.PhoneNumber = ConsoleUI.PromptString("Phone Number", required: false, defaultVal: emp.PhoneNumber);
            emp.JobTitle    = ConsoleUI.PromptString("Job Title",    defaultVal: emp.JobTitle);
            emp.Department  = ConsoleUI.PromptEnum<Department>("Department", emp.Department);
            emp.Salary      = ConsoleUI.PromptDecimal("Salary (USD)", emp.Salary);
            emp.HireDate    = ConsoleUI.PromptDate("Hire Date", emp.HireDate);
            emp.Status      = ConsoleUI.PromptEnum<EmploymentStatus>("Status", emp.Status);

            _repo.Update(emp);
            ConsoleUI.PrintSuccess($"Employee '{emp.FullName}' updated successfully.");
            ConsoleUI.PressAnyKey();
        }

        // ── DELETE ───────────────────────────────────────────────────────────
        private void DeleteEmployee()
        {
            ConsoleUI.PrintHeader("Delete Employee");

            int id = ConsoleUI.PromptInt("Enter Employee ID", 1);
            var emp = _repo.GetById(id);

            if (emp == null)
            {
                ConsoleUI.PrintError($"No employee found with ID {id}.");
                ConsoleUI.PressAnyKey();
                return;
            }

            ConsoleUI.PrintEmployeeDetail(emp);

            if (ConsoleUI.Confirm($"Are you sure you want to delete '{emp.FullName}'?"))
            {
                _repo.Delete(id);
                ConsoleUI.PrintSuccess($"Employee '{emp.FullName}' has been deleted.");
            }
            else
            {
                ConsoleUI.PrintWarning("Delete cancelled.");
            }
            ConsoleUI.PressAnyKey();
        }

        // ── VIEW PROFILE ─────────────────────────────────────────────────────
        private void ViewProfile()
        {
            ConsoleUI.PrintHeader("Employee Profile");

            int id = ConsoleUI.PromptInt("Enter Employee ID", 1);
            var emp = _repo.GetById(id);

            if (emp == null)
            {
                ConsoleUI.PrintError($"No employee found with ID {id}.");
            }
            else
            {
                ConsoleUI.PrintEmployeeDetail(emp);
            }
            ConsoleUI.PressAnyKey();
        }

        // ── FILTER BY DEPARTMENT ─────────────────────────────────────────────
        private void FilterByDepartment()
        {
            ConsoleUI.PrintHeader("Filter by Department");
            var dept = ConsoleUI.PromptEnum<Department>("Select Department");
            var results = _repo.GetByDepartment(dept);
            ConsoleUI.PrintSectionTitle($"Employees in {dept}");
            ConsoleUI.PrintEmployeeTable(results);
            ConsoleUI.PressAnyKey();
        }

        // ── FILTER BY STATUS ─────────────────────────────────────────────────
        private void FilterByStatus()
        {
            ConsoleUI.PrintHeader("Filter by Status");
            var status = ConsoleUI.PromptEnum<EmploymentStatus>("Select Status");
            var results = _repo.GetByStatus(status);
            ConsoleUI.PrintSectionTitle($"Employees with status: {status}");
            ConsoleUI.PrintEmployeeTable(results);
            ConsoleUI.PressAnyKey();
        }

        // ── DASHBOARD ────────────────────────────────────────────────────────
        private void Dashboard()
        {
            ConsoleUI.PrintHeader("Dashboard & Statistics");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Total Employees  : {_repo.TotalCount}");
            Console.WriteLine($"  Active           : {_repo.ActiveCount}");
            Console.WriteLine($"  Average Salary   : {_repo.AverageSalary:C2}");
            Console.ResetColor();

            ConsoleUI.PrintSectionTitle("Headcount by Department");
            foreach (var kv in _repo.CountByDepartment().OrderByDescending(x => x.Value))
            {
                int bar = kv.Value * 2;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"  {kv.Key,-16} ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(new string('█', bar));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($" {kv.Value}");
                Console.ResetColor();
            }

            ConsoleUI.PressAnyKey();
        }

        // ── DEMO DATA ────────────────────────────────────────────────────────
        private void SeedDemoData()
        {
            if (_repo.TotalCount > 0) return;

            var demos = new[]
            {
                new Employee { FirstName="Alice",   LastName="Johnson", Email="alice@company.com",   PhoneNumber="555-0101", JobTitle="Software Engineer",     Department=Department.Engineering,     Salary=95000,  HireDate=new DateTime(2021,3,15),  Status=EmploymentStatus.Active },
                new Employee { FirstName="Bob",     LastName="Smith",   Email="bob@company.com",     PhoneNumber="555-0102", JobTitle="HR Manager",            Department=Department.HumanResources,  Salary=72000,  HireDate=new DateTime(2019,7,1),   Status=EmploymentStatus.Active },
                new Employee { FirstName="Carol",   LastName="White",   Email="carol@company.com",   PhoneNumber="555-0103", JobTitle="Financial Analyst",     Department=Department.Finance,         Salary=83000,  HireDate=new DateTime(2020,11,20), Status=EmploymentStatus.Active },
                new Employee { FirstName="David",   LastName="Brown",   Email="david@company.com",   PhoneNumber="555-0104", JobTitle="Marketing Lead",        Department=Department.Marketing,       Salary=78000,  HireDate=new DateTime(2022,1,10),  Status=EmploymentStatus.OnLeave },
                new Employee { FirstName="Eva",     LastName="Green",   Email="eva@company.com",     PhoneNumber="555-0105", JobTitle="Senior Developer",      Department=Department.Engineering,     Salary=110000, HireDate=new DateTime(2018,5,5),   Status=EmploymentStatus.Active },
                new Employee { FirstName="Frank",   LastName="Lee",     Email="frank@company.com",   PhoneNumber="555-0106", JobTitle="Sales Representative",  Department=Department.Sales,           Salary=65000,  HireDate=new DateTime(2023,2,28),  Status=EmploymentStatus.Active },
                new Employee { FirstName="Grace",   LastName="Kim",     Email="grace@company.com",   PhoneNumber="555-0107", JobTitle="IT Support Specialist", Department=Department.IT,              Salary=58000,  HireDate=new DateTime(2022,9,12),  Status=EmploymentStatus.Active },
                new Employee { FirstName="Henry",   LastName="Adams",   Email="henry@company.com",   PhoneNumber="555-0108", JobTitle="Legal Counsel",         Department=Department.Legal,           Salary=125000, HireDate=new DateTime(2017,4,3),   Status=EmploymentStatus.Active },
            };

            foreach (var e in demos) _repo.Add(e);
        }
    }
}
