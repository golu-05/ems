using System.Diagnostics;
using System.Linq;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IEmployeeRepository _repository;

        public HomeController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var month = System.DateTime.Today.Month;
            var year = System.DateTime.Today.Year;
            var model = new DashboardViewModel
            {
                ActiveEmployees = _repository.Employees.Count(x => x.IsActive),
                Departments = _repository.Departments.Count,
                PendingLeaves = _repository.Leaves.Count(x => x.Status == LeaveStatus.Pending),
                MonthlyPayroll = _repository.Salaries.Where(x => x.Month == month && x.Year == year).Sum(x => x.NetPay),
                RecentEmployees = _repository.Employees.OrderByDescending(x => x.CreatedDate).Take(5)
            };
            return View(model);
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
