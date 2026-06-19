using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeManagementSystem.Models
{
    public interface IEmployeeRepository
    {
        IList<Employee> Employees { get; }
        IList<Department> Departments { get; }
        IList<Designation> Designations { get; }
        IList<Attendance> Attendances { get; }
        IList<Leave> Leaves { get; }
        IList<Salary> Salaries { get; }
        IList<User> Users { get; }
        User ValidateUser(string username, string password);
        void AddEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
        void DeactivateEmployee(int id);
        void AddDepartment(Department department);
        void UpdateDepartment(Department department);
        void AddDesignation(Designation designation);
        void UpdateDesignation(Designation designation);
        void MarkAttendance(Attendance attendance);
        void ApplyLeave(Leave leave);
        void ReviewLeave(int id, LeaveStatus status, int approvedBy);
        Salary GenerateSalary(int employeeId, int month, int year, decimal basic, decimal allowances, decimal deductions);
    }

    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public IList<Employee> Employees => _context.Employees.ToList();
        public IList<Department> Departments => _context.Departments.ToList();
        public IList<Designation> Designations => _context.Designations.ToList();
        public IList<Attendance> Attendances => _context.Attendances.ToList();
        public IList<Leave> Leaves => _context.Leaves.ToList();
        public IList<Salary> Salaries => _context.Salaries.ToList();
        public IList<User> Users => _context.Users.ToList();

        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Employees.Any())
            {
                return;
            }

            context.Departments.AddRange(
                new Department { DeptID = 1, DeptName = "Human Resources", DeptHead = "Alex Rivera" },
                new Department { DeptID = 2, DeptName = "Finance", DeptHead = "Mira Shah" },
                new Department { DeptID = 3, DeptName = "Engineering", DeptHead = "Noah Chen" });
            context.Designations.AddRange(
                new Designation { DesigID = 1, DesigName = "HR Manager", Level = "L4" },
                new Designation { DesigID = 2, DesigName = "Payroll Analyst", Level = "L3" },
                new Designation { DesigID = 3, DesigName = "Software Engineer", Level = "L2" });
            context.Employees.AddRange(
                new Employee { EmpID = 1, FirstName = "Alex", LastName = "Rivera", DOB = new DateTime(1988, 4, 14), Gender = "Male", Email = "alex.rivera@azurehr.local", Phone = "9000000001", DeptID = 1, DesigID = 1, JoiningDate = new DateTime(2021, 1, 10) },
                new Employee { EmpID = 2, FirstName = "Mira", LastName = "Shah", DOB = new DateTime(1991, 7, 22), Gender = "Female", Email = "mira.shah@azurehr.local", Phone = "9000000002", DeptID = 2, DesigID = 2, JoiningDate = new DateTime(2022, 3, 7) },
                new Employee { EmpID = 3, FirstName = "Noah", LastName = "Chen", DOB = new DateTime(1995, 11, 5), Gender = "Male", Email = "noah.chen@azurehr.local", Phone = "9000000003", DeptID = 3, DesigID = 3, JoiningDate = new DateTime(2023, 6, 19) });
            context.Users.AddRange(
                new User { UserID = 1, EmpID = 1, Username = "admin", PasswordHash = Hash("Admin@123"), RoleID = UserRole.Admin },
                new User { UserID = 2, EmpID = 3, Username = "employee", PasswordHash = Hash("Employee@123"), RoleID = UserRole.Employee });
            context.Attendances.Add(new Attendance { AttID = 1, EmpID = 1, Date = DateTime.Today, CheckIn = DateTime.Today.AddHours(9), Status = AttendanceStatus.Present });
            context.Leaves.Add(new Leave { LeaveID = 1, EmpID = 3, LeaveType = "Casual", FromDate = DateTime.Today.AddDays(3), ToDate = DateTime.Today.AddDays(4), Reason = "Personal work", Status = LeaveStatus.Pending });
            context.Salaries.Add(new Salary { SalaryID = 1, EmpID = 1, Month = DateTime.Today.Month, Year = DateTime.Today.Year, Basic = 65000, Allowances = 12000, Deductions = 3500 });
            context.SaveChanges();
        }

        public User ValidateUser(string username, string password)
        {
            var hash = Hash(password ?? string.Empty);
            return _context.Users.FirstOrDefault(x => x.IsActive && x.Username.ToLower() == (username ?? string.Empty).ToLower() && x.PasswordHash == hash);
        }

        public void AddEmployee(Employee employee)
        {
            employee.EmpID = Next(_context.Employees.Select(x => x.EmpID));
            employee.CreatedDate = DateTime.UtcNow;
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void UpdateEmployee(Employee employee)
        {
            var existing = _context.Employees.First(x => x.EmpID == employee.EmpID);
            existing.FirstName = employee.FirstName;
            existing.LastName = employee.LastName;
            existing.DOB = employee.DOB;
            existing.Gender = employee.Gender;
            existing.Email = employee.Email;
            existing.Phone = employee.Phone;
            existing.DeptID = employee.DeptID;
            existing.DesigID = employee.DesigID;
            existing.JoiningDate = employee.JoiningDate;
            existing.IsActive = employee.IsActive;
            existing.ModifiedDate = DateTime.UtcNow;
            _context.SaveChanges();
        }

        public void DeactivateEmployee(int id)
        {
            var employee = _context.Employees.First(x => x.EmpID == id);
            employee.IsActive = false;
            employee.ModifiedDate = DateTime.UtcNow;
            _context.SaveChanges();
        }

        public void AddDepartment(Department department)
        {
            department.DeptID = Next(_context.Departments.Select(x => x.DeptID));
            department.CreatedDate = DateTime.UtcNow;
            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public void UpdateDepartment(Department department)
        {
            var existing = _context.Departments.First(x => x.DeptID == department.DeptID);
            existing.DeptName = department.DeptName;
            existing.DeptHead = department.DeptHead;
            _context.SaveChanges();
        }

        public void AddDesignation(Designation designation)
        {
            designation.DesigID = Next(_context.Designations.Select(x => x.DesigID));
            _context.Designations.Add(designation);
            _context.SaveChanges();
        }

        public void UpdateDesignation(Designation designation)
        {
            var existing = _context.Designations.First(x => x.DesigID == designation.DesigID);
            existing.DesigName = designation.DesigName;
            existing.Level = designation.Level;
            _context.SaveChanges();
        }

        public void MarkAttendance(Attendance attendance)
        {
            attendance.AttID = Next(_context.Attendances.Select(x => x.AttID));
            _context.Attendances.Add(attendance);
            _context.SaveChanges();
        }

        public void ApplyLeave(Leave leave)
        {
            leave.LeaveID = Next(_context.Leaves.Select(x => x.LeaveID));
            leave.Status = LeaveStatus.Pending;
            _context.Leaves.Add(leave);
            _context.SaveChanges();
        }

        public void ReviewLeave(int id, LeaveStatus status, int approvedBy)
        {
            var leave = _context.Leaves.First(x => x.LeaveID == id);
            leave.Status = status;
            leave.ApprovedBy = approvedBy;
            _context.SaveChanges();
        }

        public Salary GenerateSalary(int employeeId, int month, int year, decimal basic, decimal allowances, decimal deductions)
        {
            var salary = new Salary { SalaryID = Next(_context.Salaries.Select(x => x.SalaryID)), EmpID = employeeId, Month = month, Year = year, Basic = basic, Allowances = allowances, Deductions = deductions };
            _context.Salaries.Add(salary);
            _context.SaveChanges();
            return salary;
        }

        private static int Next(IEnumerable<int> values) => values.Any() ? values.Max() + 1 : 1;

        private static string Hash(string value)
        {
            using (var sha = SHA256.Create())
            {
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(value)));
            }
        }
    }
}
