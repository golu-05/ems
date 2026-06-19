using System.Linq;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly IEmployeeRepository _repository;
        public AttendanceController(IEmployeeRepository repository) { _repository = repository; }
        public IActionResult Index() => View(_repository.Attendances.OrderByDescending(x => x.Date));
        public IActionResult Mark()
        {
            ViewBag.Employees = new SelectList(_repository.Employees.Where(x => x.IsActive), "EmpID", "FullName");
            return View(new Attendance());
        }
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Mark(Attendance attendance)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Employees = new SelectList(_repository.Employees.Where(x => x.IsActive), "EmpID", "FullName");
                return View(attendance);
            }
            _repository.MarkAttendance(attendance);
            return RedirectToAction(nameof(Index));
        }
    }
}
