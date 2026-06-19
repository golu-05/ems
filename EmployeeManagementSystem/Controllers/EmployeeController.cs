using System.Linq;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index(string search)
        {
            var employees = _repository.Employees.AsEnumerable();
            if (User.IsInRole("Employee"))
            {
                var id = int.Parse(User.FindFirst("EmployeeId").Value);
                employees = employees.Where(x => x.EmpID == id);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                employees = employees.Where(x => x.FullName.ToLower().Contains(search.ToLower()) || x.Email.ToLower().Contains(search.ToLower()));
            }
            return View(employees.OrderBy(x => x.FirstName));
        }

        public IActionResult Details(int id)
        {
            return View(_repository.Employees.First(x => x.EmpID == id));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            FillLists();
            return View(new Employee());
        }

        [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                FillLists();
                return View(employee);
            }
            _repository.AddEmployee(employee);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            FillLists();
            return View(_repository.Employees.First(x => x.EmpID == id));
        }

        [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
        public IActionResult Edit(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                FillLists();
                return View(employee);
            }
            _repository.UpdateEmployee(employee);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Deactivate(int id)
        {
            _repository.DeactivateEmployee(id);
            return RedirectToAction(nameof(Index));
        }

        private void FillLists()
        {
            ViewBag.Departments = new SelectList(_repository.Departments, "DeptID", "DeptName");
            ViewBag.Designations = new SelectList(_repository.Designations, "DesigID", "DesigName");
        }
    }
}
