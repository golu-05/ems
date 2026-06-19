using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public enum UserRole { Admin = 1, Employee = 2 }
    public enum AttendanceStatus { Present, Absent, Leave }
    public enum LeaveStatus { Pending, Approved, Rejected }

    public class Department
    {
        public int DeptID { get; set; }
        [Required, Display(Name = "Department")]
        public string DeptName { get; set; }
        [Display(Name = "Head")]
        public string DeptHead { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

    public class Designation
    {
        public int DesigID { get; set; }
        [Required, Display(Name = "Designation")]
        public string DesigName { get; set; }
        [Required]
        public string Level { get; set; }
    }

    public class Employee
    {
        public int EmpID { get; set; }
        [Required, Display(Name = "First name")]
        public string FirstName { get; set; }
        [Required, Display(Name = "Last name")]
        public string LastName { get; set; }
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, Phone]
        public string Phone { get; set; }
        [Display(Name = "Department")]
        public int DeptID { get; set; }
        [Display(Name = "Designation")]
        public int DesigID { get; set; }
        [DataType(DataType.Date), Display(Name = "Joining date")]
        public DateTime JoiningDate { get; set; } = DateTime.Today;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public string FullName => (FirstName + " " + LastName).Trim();
    }

    public class Attendance
    {
        public int AttID { get; set; }
        public int EmpID { get; set; }
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;
        [DataType(DataType.Time)]
        public DateTime? CheckIn { get; set; }
        [DataType(DataType.Time)]
        public DateTime? CheckOut { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
    }

    public class Leave
    {
        public int LeaveID { get; set; }
        public int EmpID { get; set; }
        [Required, Display(Name = "Leave type")]
        public string LeaveType { get; set; }
        [DataType(DataType.Date), Display(Name = "From")]
        public DateTime FromDate { get; set; } = DateTime.Today;
        [DataType(DataType.Date), Display(Name = "To")]
        public DateTime ToDate { get; set; } = DateTime.Today;
        [Required]
        public string Reason { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public int? ApprovedBy { get; set; }
    }

    public class Salary
    {
        public int SalaryID { get; set; }
        public int EmpID { get; set; }
        public int Month { get; set; } = DateTime.Today.Month;
        public int Year { get; set; } = DateTime.Today.Year;
        public decimal Basic { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay => Basic + Allowances - Deductions;
    }

    public class User
    {
        public int UserID { get; set; }
        public int EmpID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public UserRole RoleID { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class DashboardViewModel
    {
        public int ActiveEmployees { get; set; }
        public int Departments { get; set; }
        public int PendingLeaves { get; set; }
        public decimal MonthlyPayroll { get; set; }
        public IEnumerable<Employee> RecentEmployees { get; set; }
    }
}
