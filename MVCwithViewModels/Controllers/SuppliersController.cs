using Microsoft.AspNetCore.Mvc;
using MVCwithDB.Models;
using MVCwithDB.Services;
using MVCwithDB.ViewModels;

namespace MVCwithDB.Controllers
{
    public class SuppliersController : Controller
    {
        SupplierService ss = new SupplierService();
        [HttpGet]
        public IActionResult Index() => View(ss.List());
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var supplierVM = ss.Get(id);
                return View(supplierVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public IActionResult Create(SupplierVM supplierVM)
        {

            try
            {
                ss.Add(ss.VM2Supplier(supplierVM));
                return RedirectToAction("Index");
            }
            catch
            {
                return View(supplierVM);
            }
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var supplierVM = ss.Get(id);
                return View(supplierVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPost]
        public IActionResult Edit(int id, SupplierVM supplierVM)
        {
            if (supplierVM.TedarikciNo != id) return NotFound();

            var supplier = ss.VM2Supplier(supplierVM);

            if (supplier is null) return NotFound();

            try
            {
                ss.Update(supplier);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(supplierVM);
            }
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                var supplierVM = ss.Get(id);
                return View(supplierVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var supplierVM = ss.Get(id);

            if (supplierVM is null) return NotFound();

            var supplier = ss.VM2Supplier(supplierVM);

            if (supplier is null) return NotFound();
            try
            {
                ss.Delete(supplier);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
