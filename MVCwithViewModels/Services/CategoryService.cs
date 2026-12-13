using Microsoft.EntityFrameworkCore;
using MVCwithDB.Models;
using MVCwithDB.ViewModels;
using MVCwithViewModels.Services;

namespace MVCwithDB.Services
{
    public class CategoryService : BaseService<Category>
    {
        public IEnumerable<CategoryVM> List() => DB.Categories.Select(c => Category2VM(c));
        public CategoryVM? Get(int id) => DB.Categories.Where(c => c.CategoryId == id).Select(c => Category2VM(c)).AsNoTracking().FirstOrDefault();
        private static CategoryVM Category2VM(Category category) => new CategoryVM
        {
            Aciklama = category.Description,
            KategoriAd = category.CategoryName,
            KategoriNo = category.CategoryId
        };
        public Category VM2Category(CategoryVM categoryVM) => new Category
        {
            Description = categoryVM.Aciklama,
            CategoryName = categoryVM.KategoriAd,
            CategoryId = categoryVM.KategoriNo
        };
    }
}
