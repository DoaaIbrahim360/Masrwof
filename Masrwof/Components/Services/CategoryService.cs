using Masrwof.Components.Data;
using Masrwof.Components.interfaces;
using Masrwof.Components.Model;
using Microsoft.EntityFrameworkCore;

namespace Masrwof.Components.Services
{
    public class CategoryService : InterfaceCategory
    {
        private readonly AppDbContext _db;

        public CategoryService(AppDbContext db)
        {
            _db = db;
        }

        public void AddCategory(Category category)
        {
            if (category.Id == Guid.Empty)
                category.Id = Guid.NewGuid();

            _db.Category.Add(category);
            _db.SaveChanges();
        }

        public void DeleteCategory(Guid id)
        {
            var category = _db.Category.Find(id);
            if (category == null) return;

            if (_db.Expenses.Any(e => e.CategoryId == id))
                throw new InvalidOperationException("لا يمكن حذف تصنيف مرتبط بمصروفات.");

            _db.Category.Remove(category);
            _db.SaveChanges();
        }

        public List<Category> GetAllCategory()
        {
            return _db.Category.OrderBy(c => c.Name).ToList();
        }

        public Category? GetCategoryById(Guid id)
        {
            return _db.Category.Find(id);
        }

        public decimal GetTotalCategory()
        {
            return _db.Expenses.Sum(e => e.Amount);
        }

        public void UpdateCategory(Category category)
        {
            _db.Category.Update(category);
            _db.SaveChanges();
        }
    }
}