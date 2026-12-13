using Microsoft.EntityFrameworkCore;
using MVCwithDB.Models;
using MVCwithDB.ViewModels;
using MVCwithViewModels.Services;
using System.Diagnostics.Metrics;
using System.Net;

namespace MVCwithDB.Services
{
    public class SupplierService : BaseService<Supplier>
    {
        public IEnumerable<SupplierVM> List() => (from s in DB.Suppliers select Supplier2VM(s));
        public SupplierVM? Get(int id) => DB.Suppliers.Where(s => s.SupplierId == id).Select(s => Supplier2VM(s)).AsNoTracking().FirstOrDefault();
        private static SupplierVM Supplier2VM(Supplier s) => new SupplierVM
        {
            Adres = s.Address,
            Fax = s.Fax,
            PostaKodu = s.PostalCode,
            Sehir = s.City,
            SirketAd = s.CompanyName,
            TedarikciNo = s.SupplierId,
            Telefon = s.Phone,
            Ulke = s.Country,
            Unvan = s.ContactTitle,
            Yetkili = s.ContactName
        };
        public Supplier VM2Supplier(SupplierVM s) => new Supplier
        {
            Address = s.Adres,
            Fax = s.Fax,
            PostalCode = s.PostaKodu,
            City = s.Sehir,
            CompanyName = s.SirketAd,
            SupplierId = s.TedarikciNo,
            Phone = s.Telefon,
            Country = s.Ulke,
            ContactTitle = s.Unvan,
            ContactName = s.Yetkili
        };
    }
}
