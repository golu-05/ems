using System.Linq;
using System.Text;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly IEmployeeRepository _repository;
        public ReportsController(IEmployeeRepository repository) { _repository = repository; }

        public IActionResult EmployeesCsv()
        {
            var csv = new StringBuilder();
            csv.AppendLine("EmpID,Name,Email,Phone,Active");
            foreach (var employee in _repository.Employees.OrderBy(x => x.EmpID))
            {
                csv.AppendLine($"{employee.EmpID},{employee.FullName},{employee.Email},{employee.Phone},{employee.IsActive}");
            }
            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "employees.csv");
        }
    }
}
