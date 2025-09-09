using Microsoft.AspNetCore.Mvc;
using RepositoryWithMVC.Repository;
using rep_pattern_demo.Models;

namespace RepositoryWithMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;

        // Use DI with repository (preferred way)
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public ActionResult Index()
        {
            var model = _employeeRepository.GetAllEmployee();
            return View(model);
        }

        public ActionResult AddEmployee()
        {
            if (TempData["Failed"] != null)
            {
                ViewBag.Failed = "Add Employee Failed";
            }
            return View();
        }

        [HttpPost]
        public ActionResult AddEmployee(Employee model)
        {
            if (ModelState.IsValid)
            {
                int result = _employeeRepository.AddEmployee(model);
                if (result > 0)
                {
                    return RedirectToAction("Index", "Employee");
                }
                else
                {
                    TempData["Failed"] = "Failed";
                    return RedirectToAction("AddEmployee", "Employee");
                }
            }
            return View(model);
        }

        public ActionResult EditEmployee(int employeeId)
        {
            if (TempData["Failed"] != null)
            {
                ViewBag.Failed = "Edit Employee Failed";
            }

            Employee model = _employeeRepository.GetEmployeeById(employeeId);
            return View(model);
        }

        [HttpPost]
        public ActionResult EditEmployee(Employee model)
        {
            if (ModelState.IsValid)
            {
                int result = _employeeRepository.UpdateEmployee(model);
                if (result > 0)
                {
                    return RedirectToAction("Index", "Employee");
                }
                else
                {
                    TempData["Failed"] = "Failed";
                    return RedirectToAction("EditEmployee", new { employeeId = model.EmployeeId });
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult DeleteEmployee(int EmployeeId)
        {
            if (EmployeeId <= 0)
            {
                return BadRequest();
            }

            var emp = _employeeRepository.GetEmployeeById(EmployeeId);
            if (emp == null)
            {
                return NotFound();
            }

            _employeeRepository.DelectEmployee(EmployeeId);
            return RedirectToAction("Index");
        }
    }
}
