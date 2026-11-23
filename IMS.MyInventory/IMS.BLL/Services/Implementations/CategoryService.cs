using IMS.BLL.Services.Interfaces;
using IMS.DAL.Repositories.Interfaces;
using IMS.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.BLL.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _CategoryRepository;
        public CategoryService(ICategoryRepository categoryRepository) {
            _CategoryRepository = categoryRepository;
        }

        public IEnumerable<Category> GetALLCategory()
        {
            return _CategoryRepository.GetAll();
        }
        public Category GetCategoryById(int id)
        {
            return _CategoryRepository.GetById(id);
        }
        public void UpdateCategory(Category category)
        {
            _CategoryRepository.Update(category);
            _CategoryRepository.SaveChanges();
        }
        public void AddCategory(Category category)
        {
            _CategoryRepository.Add(category);
            _CategoryRepository.SaveChanges();
        }
        public void DeleteCategory(Category category) 
        {
            _CategoryRepository.Delete(category);
            _CategoryRepository.SaveChanges();
        }
    }
}
