using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCwithDB.Models;
using MVCwithDB.Services;
using MVCwithDB.ViewModels;

namespace MVCwithDB.Controllers
{
    public class ProductsController : Controller
    {
        ProductService ps = new ProductService();
        CategoryService cs = new CategoryService();
        SupplierService ss = new SupplierService();
        // GET: ProductsController
        public ActionResult Index()
        {
            //return View(DB.Products);
            #region LINQ
            //IEnumerable<Product> products1 = from p in DB.Products
            //                                 join c in DB.Categories on p.CategoryId equals c.CategoryId
            //                                 select new Product
            //                                 {
            //                                     CategoryId = p.CategoryId,
            //                                     Discontinued = p.Discontinued,
            //                                     ProductId = p.ProductId,
            //                                     ProductName = p.ProductName,
            //                                     QuantityPerUnit = p.QuantityPerUnit,
            //                                     ReorderLevel = p.ReorderLevel,
            //                                     SupplierId = p.SupplierId,
            //                                     UnitPrice = p.UnitPrice,
            //                                     UnitsInStock = p.UnitsInStock,
            //                                     UnitsOnOrder = p.UnitsOnOrder,
            //                                     Category = c
            //                                 };
            #endregion

            #region LAMBDA
            //IEnumerable<Product> products2 = DB.Products.Join(DB.Categories, p => p.CategoryId, c => c.CategoryId, (p, c) =>

            //new Product
            //{
            //    CategoryId = p.CategoryId,
            //    Discontinued = p.Discontinued,
            //    ProductId = p.ProductId,
            //    ProductName = p.ProductName,
            //    QuantityPerUnit = p.QuantityPerUnit,
            //    ReorderLevel = p.ReorderLevel,
            //    SupplierId = p.SupplierId,
            //    UnitPrice = p.UnitPrice,
            //    UnitsInStock = p.UnitsInStock,
            //    UnitsOnOrder = p.UnitsOnOrder,
            //    Category = c
            //});
            #endregion

            //IEnumerable<Product> products3 = DB.Products.Include(p => p.Category).Include(p => p.Supplier);

            return View(ps.List());
        }

        // GET: ProductsController/Details/5
        public ActionResult Details(int id)
        {
            //Product? product = DB.Products.Include(p => p.Category).Where(p => p.ProductId == id).FirstOrDefault();
            //if (product == null) return NotFound();
            return View(ps.Get(id));
        }

        // GET: ProductsController/Create
        public ActionResult Create()
        {
            //ViewBag.CategoryId = new SelectList(DB.Categories, "CategoryId", "CategoryName");

            ViewBag.CategoryId = cs.List().Select(p => new SelectListItem { Text = p.KategoriAd, Value = p.KategoriNo.ToString() });

            ViewBag.SupplierId = ss.List().Select(s => new SelectListItem { Text = s.SirketAd, Value = s.TedarikciNo.ToString() });
            return View();
        }

        // POST: ProductsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductVM productVM)
        {
            try
            {
                ps.Add(ps.VM2Product(productVM));
                return RedirectToAction("Index");
            }
            catch
            {
                return View(productVM);
            }
        }

        // GET: ProductsController/Edit/5
        public ActionResult Edit(int id)
        {
            ProductVM? productVM = ps.Get(id);
            if (productVM == null) return NotFound();

            ViewBag.CategoryId = cs.List().Select(p => new SelectListItem { Text = p.KategoriAd, Value = p.KategoriNo.ToString() });

            ViewBag.SupplierId = ss.List().Select(s => new SelectListItem { Text = s.SirketAd, Value = s.TedarikciNo.ToString() });
            return View(productVM);
        }

        // POST: ProductsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ProductVM productVM)
        {
            if (productVM.UrunNo != id) return NotFound();

            var product = ps.VM2Product(productVM);

            if (product is null) return NotFound();
            try
            {
                ps.Update(ps.VM2Product(productVM));
                return RedirectToAction("Index");
            }
            catch
            {
                return View(productVM);
            }
        }

        // GET: ProductsController/Delete/5
        public ActionResult Delete(int id)
        {
            ProductVM? productVM = ps.Get(id);
            if (productVM == null) return NotFound();
            return View(productVM);
        }

        // POST: ProductsController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var productVM = ps.Get(id);

            if (productVM is null) return NotFound();

            var product = ps.VM2Product(productVM);

            if (product is null) return NotFound();
            try
            {
                ps.Delete(product);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
