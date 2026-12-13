using Microsoft.AspNetCore.Mvc;
using MVCwithDB.Models;
using MVCwithDB.Services;
using MVCwithDB.ViewModels;

namespace MVCwithDB.Controllers
{
    public class ShippersController : Controller
    {
        ShipperService ss = new ShipperService();
        [HttpGet]
        public IActionResult Index() => View(ss.List());
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var shipperVM = ss.Get(id);
                return View(shipperVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public IActionResult Create(ShipperVM shipperVM)
        {

            try
            {
                ss.Add(ss.VM2Shipper(shipperVM));
                return RedirectToAction("Index");
            }
            catch
            {
                return View(shipperVM);
            }
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var shipperVM = ss.Get(id);
                return View(shipperVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPost]
        public IActionResult Edit(int id, ShipperVM shipperVM)
        {
            if (shipperVM.KargoNo != id) return NotFound();

            var shipper = ss.VM2Shipper(shipperVM);

            if (shipper is null) return NotFound();

            try
            {
                ss.Update(shipper);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(shipperVM);
            }
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                var shipperVM = ss.Get(id);
                return View(shipperVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var shipperVM = ss.Get(id);

            if (shipperVM is null) return NotFound();

            var shipper = ss.VM2Shipper(shipperVM);

            if (shipper is null) return NotFound();
            try
            {
                ss.Delete(shipper);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
