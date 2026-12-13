using Microsoft.AspNetCore.Mvc;
using MVCwithDB.Models;
using MVCwithDB.Services;
using MVCwithDB.ViewModels;

namespace MVCwithDB.Controllers
{
    public class EmployeesController : Controller
    {
        EmployeeService es = new EmployeeService();
        [HttpGet]
        public IActionResult Index() => View(es.List());
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var employeeVM = es.Get(id);
                return View(employeeVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public IActionResult Create(EmployeeVM employeeVM)
        {

            try
            {
                es.Add(es.VM2Employee(employeeVM));
                return RedirectToAction("Index");
            }
            catch
            {
                return View(employeeVM);
            }
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var employeeVM = es.Get(id);
                return View(employeeVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPost]
        public IActionResult Edit(int id, EmployeeVM employeeVM)
        {
            if (employeeVM.CalisanNo != id) return NotFound();

            var employee = es.VM2Employee(employeeVM);

            if (employee is null) return NotFound();

            try
            {
                es.Update(employee);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(employeeVM);
            }
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                var employeeVM = es.Get(id);
                return View(employeeVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var employeeVM = es.Get(id);

            if (employeeVM is null) return NotFound();

            var employee = es.VM2Employee(employeeVM);

            if (employee is null) return NotFound();
            try
            {
                es.Delete(employee);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
