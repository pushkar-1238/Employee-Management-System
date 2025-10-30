using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using EmployeeManagement.Services;

namespace EmployeeManagement.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _service;
        public EmployeesController(IEmployeeService service) => _service = service;

        public IActionResult Index()
        {
            var emps = _service.GetAll();
            return View(emps);
        }

        public IActionResult Details(int id)
        {
            var e = _service.GetById(id);
            if (e == null) return NotFound();
            return View(e);
        }

        public IActionResult Create() => View(new Employee());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee emp)
        {
            if (!ModelState.IsValid) return View(emp);
            _service.Create(emp);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var e = _service.GetById(id);
            if (e == null) return NotFound();
            return View(e);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee emp)
        {
            if (!ModelState.IsValid) return View(emp);
            if (!_service.Update(emp)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var e = _service.GetById(id);
            if (e == null) return NotFound();
            return View(e);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
