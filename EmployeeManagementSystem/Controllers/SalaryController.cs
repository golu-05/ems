using System.Linq;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class SalaryController : Controller
    {
        private readonly IEmployeeRepository _repository;
        public SalaryController(IEmployeeRepository repository) { _repository = repository; }

        public IActionResult Index()
        {
            var salaries = _repository.Salaries.AsEnumerable();
            if (User.IsInRole("Employee"))
            {
                var id = int.Parse(User.FindFirst("EmployeeId").Value);
                salaries = salaries.Where(x => x.EmpID == id);
            }
            return View(salaries.OrderByDescending(x => x.Year).ThenByDescending(x => x.Month));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Generate()
        {
            ViewBag.Employees = new SelectList(_repository.Employees.Where(x => x.IsActive), "EmpID", "FullName");
            return View(new Salary());
        }

        [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
        public IActionResult Generate(Salary salary)
        {
            _repository.GenerateSalary(salary.EmpID, salary.Month, salary.Year, salary.Basic, salary.Allowances, salary.Deductions);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Payslip(int id) => View(_repository.Salaries.First(x => x.SalaryID == id));
    }
}
