using System.Linq;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class LeaveController : Controller
    {
        private readonly IEmployeeRepository _repository;
        public LeaveController(IEmployeeRepository repository) { _repository = repository; }

        public IActionResult Index()
        {
            var leaves = _repository.Leaves.AsEnumerable();
            if (User.IsInRole("Employee"))
            {
                var id = int.Parse(User.FindFirst("EmployeeId").Value);
                leaves = leaves.Where(x => x.EmpID == id);
            }
            return View(leaves.OrderByDescending(x => x.FromDate));
        }

        public IActionResult Apply()
        {
            ViewBag.Employees = new SelectList(_repository.Employees.Where(x => x.IsActive), "EmpID", "FullName");
            return View(new Leave { EmpID = int.Parse(User.FindFirst("EmployeeId").Value) });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Apply(Leave leave)
        {
            if (User.IsInRole("Employee")) leave.EmpID = int.Parse(User.FindFirst("EmployeeId").Value);
            if (!ModelState.IsValid)
            {
                ViewBag.Employees = new SelectList(_repository.Employees.Where(x => x.IsActive), "EmpID", "FullName");
                return View(leave);
            }
            _repository.ApplyLeave(leave);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Approve() => View(_repository.Leaves.Where(x => x.Status == LeaveStatus.Pending).OrderBy(x => x.FromDate));

        [Authorize(Roles = "Admin")]
        public IActionResult Review(int id, LeaveStatus status)
        {
            _repository.ReviewLeave(id, status, int.Parse(User.FindFirst("EmployeeId").Value));
            return RedirectToAction(nameof(Approve));
        }
    }
}
