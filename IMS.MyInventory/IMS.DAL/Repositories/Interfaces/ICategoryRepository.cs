using IMS.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.DAL.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAll();
        Category? GetById(int id);
        void Add(Category category);
        void Update(Category category);
        void Delete(Category category);
        void SaveChanges();


    }
}
