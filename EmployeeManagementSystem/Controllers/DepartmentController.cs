using System.Linq;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {
        private readonly IEmployeeRepository _repository;
        public DepartmentController(IEmployeeRepository repository) { _repository = repository; }
        public IActionResult Index() => View(_repository.Departments.OrderBy(x => x.DeptName));
        public IActionResult Create() => View(new Department());
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Department department)
        {
            if (!ModelState.IsValid) return View(department);
            _repository.AddDepartment(department);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id) => View(_repository.Departments.First(x => x.DeptID == id));
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(Department department)
        {
            if (!ModelState.IsValid) return View(department);
            _repository.UpdateDepartment(department);
            return RedirectToAction(nameof(Index));
        }
    }
}
