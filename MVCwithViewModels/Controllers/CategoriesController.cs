using Microsoft.AspNetCore.Mvc;
using MVCwithDB.Models;
using MVCwithDB.Services;
using MVCwithDB.ViewModels;

namespace MVCwithDB.Controllers
{
    public class CategoriesController : Controller
    {
        CategoryService cs = new CategoryService();
        [HttpGet]
        public IActionResult Index() => View(cs.List());
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var categoryVM = cs.Get(id);
                return View(categoryVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public IActionResult Create(CategoryVM categoryVM)
        {

            try
            {
                cs.Add(cs.VM2Category(categoryVM));
                return RedirectToAction("Index");
            }
            catch
            {
                return View(categoryVM);
            }
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var categoryVM = cs.Get(id);
                return View(categoryVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPost]
        public IActionResult Edit(int id, CategoryVM categoryVM)
        {
            if (categoryVM.KategoriNo != id) return NotFound();

            var category = cs.VM2Category(categoryVM);

            if (category is null) return NotFound();

            try
            {
                cs.Update(category);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(categoryVM);
            }
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                var categoryVM = cs.Get(id);
                return View(categoryVM);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var categoryVM = cs.Get(id);

            if (categoryVM is null) return NotFound();

            var category = cs.VM2Category(categoryVM);

            if (category is null) return NotFound();
            try
            {
                cs.Delete(category);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
