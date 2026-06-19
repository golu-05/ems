using System.Linq;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DesignationController : Controller
    {
        private readonly IEmployeeRepository _repository;
        public DesignationController(IEmployeeRepository repository) { _repository = repository; }
        public IActionResult Index() => View(_repository.Designations.OrderBy(x => x.DesigName));
        public IActionResult Create() => View(new Designation());
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Designation designation)
        {
            if (!ModelState.IsValid) return View(designation);
            _repository.AddDesignation(designation);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id) => View(_repository.Designations.First(x => x.DesigID == id));
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(Designation designation)
        {
            if (!ModelState.IsValid) return View(designation);
            _repository.UpdateDesignation(designation);
            return RedirectToAction(nameof(Index));
        }
    }
}
