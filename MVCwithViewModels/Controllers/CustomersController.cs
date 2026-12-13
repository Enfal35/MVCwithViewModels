using Microsoft.AspNetCore.Mvc;
using MVCwithDB.Models;
using MVCwithDB.Services;
using MVCwithDB.ViewModels;

namespace MVCwithDB.Controllers
{
    public class CustomersController : Controller
    {
        CustomerService cs = new CustomerService();
        [HttpGet]
        public IActionResult Index() => View(cs.List());
        [HttpGet]
        public IActionResult Details(string id) => View(cs.Get(id));
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CustomerVM customerVM)
        {
            try
            {
                cs.Add(cs.VM2Customer(customerVM));
                return RedirectToAction("Index");
            }
            catch
            {
                return View(customerVM);
            }
        }
        [HttpGet]
        public IActionResult Edit(string id) => View(cs.Get(id));
        [HttpPost]
        public IActionResult Edit(string id, CustomerVM customerVM)
        {
            if (customerVM.MusteriNo != id) return NotFound();
            try
            {
                cs.Update(cs.VM2Customer(customerVM));
                return RedirectToAction("Index");
            }
            catch
            {
                return View(customerVM);
            }
        }
        [HttpGet]
        public IActionResult Delete(string id) => View(cs.Get(id));
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            try
            {
                cs.Delete(cs.VM2Customer(cs.Get(id)));
                return RedirectToAction("Index");
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
