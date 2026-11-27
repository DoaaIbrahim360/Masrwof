using Masrwof.Components.Model;
using System;
using System.Collections.Generic;
using System.Text;
namespace Masrwof.Components.interfaces
{
   public interface InterfaceCategory
    {
        void UpdateCategory(Category expense);
        List<Category> GetAllCategory();
        void AddCategory(Category category);
        void DeleteCategory(Guid id);
        decimal GetTotalCategory();
         Category? GetCategoryById(Guid id);
    }
}
