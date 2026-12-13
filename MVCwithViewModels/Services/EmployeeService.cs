using Microsoft.EntityFrameworkCore;
using MVCwithDB.Models;
using MVCwithDB.ViewModels;
using MVCwithViewModels.Services;

namespace MVCwithDB.Services
{
    public class EmployeeService : BaseService<Employee>
    {
        public IEnumerable<EmployeeVM> List() => (from e in DB.Employees select Employee2VM(e));
        public EmployeeVM? Get(int id) => DB.Employees.Where(e => e.EmployeeId == id).Select(e => Employee2VM(e)).AsNoTracking().FirstOrDefault();
        private static EmployeeVM Employee2VM(Employee e) => new EmployeeVM
        {
            CalisanNo = e.EmployeeId,
            Ad = e.FirstName,
            Soyad = e.LastName,
            Unvan = e.Title
        };
        public Employee VM2Employee(EmployeeVM employeeVM) => new Employee
        {
            EmployeeId = employeeVM.CalisanNo,
            FirstName = employeeVM.Ad,
            LastName = employeeVM.Soyad,
            Title = employeeVM.Unvan
        };
    }
}
