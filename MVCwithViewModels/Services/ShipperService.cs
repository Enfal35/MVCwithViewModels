using Microsoft.EntityFrameworkCore;
using MVCwithDB.Models;
using MVCwithDB.ViewModels;
using MVCwithViewModels.Services;

namespace MVCwithDB.Services
{
    public class ShipperService : BaseService<Shipper>
    {
        public IEnumerable<ShipperVM> List() => (from s in DB.Shippers select Shipper2VM(s));
        public ShipperVM? Get(int id) => DB.Shippers.Where(s => s.ShipperId == id).Select(s => Shipper2VM(s)).AsNoTracking().FirstOrDefault();
        private static ShipperVM Shipper2VM(Shipper s) => new ShipperVM
        {
            KargoAd = s.CompanyName,
            KargoNo = s.ShipperId,
            Telefon = s.Phone
        };
        public Shipper VM2Shipper(ShipperVM s) => new Shipper
        {
            CompanyName = s.KargoAd,
            ShipperId = s.KargoNo,
            Phone = s.Telefon
        };
    }
}
