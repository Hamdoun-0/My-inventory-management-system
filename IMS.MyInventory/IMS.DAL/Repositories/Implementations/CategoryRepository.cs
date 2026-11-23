using IMS.DAL.Context;
using IMS.DAL.Repositories.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.DAL.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context) 
        {
            _context = context;

        }

        public IEnumerable<Category> GetAll() 
        {
            return _context.Categories.ToList();
        }   

        public Category? GetById(int id) 
        {
            return _context.Categories.Find(id);
        }

        public void Add(Category category)
        {
             _context.Categories.Add(category);
        }

        public void Update(Category category) {
            _context.Categories.Update(category);
        }

        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
        } 

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

    }
}
