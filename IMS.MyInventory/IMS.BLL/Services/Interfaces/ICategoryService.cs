using IMS.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.BLL.Services.Interfaces
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetALLCategory();
        Category? GetCategoryById(int id);
        void AddCategory(Category category);
        void UpdateCategory(Category category);
        void DeleteCategory(Category category);

    }
}
