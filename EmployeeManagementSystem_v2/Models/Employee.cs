namespace EmployeeManagementSystem.Models
{
    public enum Department
    {
        Engineering,
        HumanResources,
        Finance,
        Marketing,
        Sales,
        Operations,
        IT,
        Legal
    }

    public enum EmploymentStatus
    {
        Active,
        Inactive,
        OnLeave,
        Terminated
    }

    // ── STRUCT: lightweight value type for contact details ───────────────────
    public struct ContactInfo
    {
        public string Email       { get; set; }
        public string PhoneNumber { get; set; }

        public ContactInfo(string email, string phoneNumber)
        {
            Email       = email;
            PhoneNumber = phoneNumber;
        }

        public override string ToString() => $"{Email} | {PhoneNumber}";
    }

    // ── ABSTRACT BASE CLASS ──────────────────────────────────────────────────
    public abstract class Person
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName  { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";

        // Every person subtype must define how it displays a summary line
        public abstract string GetSummary();
    }

    // ── EMPLOYEE extends Person ──────────────────────────────────────────────
    public class Employee : Person
    {
        public int           Id          { get; set; }
        public ContactInfo   Contact     { get; set; }
        public Department    Department  { get; set; }
        public string        JobTitle    { get; set; } = string.Empty;
        public decimal       Salary      { get; set; }
        public DateTime      HireDate    { get; set; }
        public EmploymentStatus Status   { get; set; }

        // Convenience pass-throughs kept for compatibility with the rest of the app
        public string Email
        {
            get => Contact.Email;
            set => Contact = new ContactInfo(value, Contact.PhoneNumber);
        }

        public string PhoneNumber
        {
            get => Contact.PhoneNumber;
            set => Contact = new ContactInfo(Contact.Email, value);
        }

        public int YearsOfService =>
            (int)((DateTime.Now - HireDate).TotalDays / 365.25);

        // Fulfils the abstract contract declared in Person
        public override string GetSummary() =>
            $"[{Id:D4}] {FullName} — {JobTitle} ({Department})";

        public override string ToString() =>
            $"[{Id:D4}] {FullName} | {JobTitle} | {Department} | {Status}";
    }
}
