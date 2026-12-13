using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using MVCwithDB.Models;
using MVCwithDB.ViewModels;
using MVCwithViewModels.Services;

namespace MVCwithDB.Services
{
    public class ProductService : BaseService<Product>
    {
        public IEnumerable<ProductVM> List() => (from p in DB.Products
                                                 join c in DB.Categories on p.CategoryId equals c.CategoryId
                                                 join s in DB.Suppliers on p.SupplierId equals s.SupplierId
                                                 select
                                                 new ProductVM
                                                 {
                                                     Fiyat = p.UnitPrice,
                                                     KategoriNo = p.CategoryId,
                                                     StokAdet = p.UnitsInStock,
                                                     TedarikciNo = p.SupplierId,
                                                     UrunAd = p.ProductName,
                                                     UrunNo = p.ProductId,
                                                     category = p.Category,
                                                     supplier = p.Supplier,
                                                 }
                                                 ).ToList();
        public ProductVM? Get(int id) => (from p in DB.Products
                                          join c in DB.Categories on p.CategoryId equals c.CategoryId
                                          join s in DB.Suppliers on p.SupplierId equals s.SupplierId
                                          where p.ProductId == id
                                          select new ProductVM
                                          {
                                              Fiyat = p.UnitPrice,
                                              KategoriNo = p.CategoryId,
                                              StokAdet = p.UnitsInStock,
                                              TedarikciNo = p.SupplierId,
                                              UrunAd = p.ProductName,
                                              UrunNo = p.ProductId,
                                              category = p.Category,
                                              supplier = p.Supplier,
                                          }).AsNoTracking().FirstOrDefault();

        public Product VM2Product(ProductVM productVM) => new Product
        {
            UnitPrice = productVM.Fiyat,
            CategoryId = productVM.KategoriNo,
            UnitsInStock = productVM.StokAdet,
            SupplierId = productVM.TedarikciNo,
            ProductName = productVM.UrunAd,
            ProductId = productVM.UrunNo
        };
    }
}
