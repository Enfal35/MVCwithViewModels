using Microsoft.EntityFrameworkCore;
using MVCwithDB.Models;
using MVCwithDB.ViewModels;
using MVCwithViewModels.Services;
using System.Diagnostics.Metrics;
using System.Net;

namespace MVCwithDB.Services
{
    public class CustomerService : BaseService<Customer>
    {
        public IEnumerable<CustomerVM> List() => (from c in DB.Customers select Customer2VM(c));
        public CustomerVM? Get(string id) => DB.Customers.Where(c => c.CustomerId == id).Select(c => Customer2VM(c)).AsNoTracking().FirstOrDefault();
        private static CustomerVM Customer2VM(Customer customer) => new CustomerVM
        {
            Adres = customer.Address,
            Fax = customer.Fax,
            MusteriNo = customer.CustomerId,
            PostaKodu = customer.PostalCode,
            Sehir = customer.City,
            SirketAd = customer.CompanyName,
            Telefon = customer.Phone,
            Ulke = customer.Country,
            Unvan = customer.ContactTitle,
            Yetkili = customer.ContactName
        };
        public Customer VM2Customer(CustomerVM customerVM) => new Customer
        {
            Address = customerVM.Adres,
            Fax = customerVM.Fax,
            CustomerId = customerVM.MusteriNo,
            PostalCode = customerVM.PostaKodu,
            City = customerVM.Sehir,
            CompanyName = customerVM.SirketAd,
            Phone = customerVM.Telefon,
            Country = customerVM.Ulke,
            ContactTitle = customerVM.Unvan,
            ContactName = customerVM.Yetkili
        };
    }
}
