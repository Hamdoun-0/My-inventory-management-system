using Microsoft.AspNetCore.Mvc;
using IMS.BLL.Services.Interfaces;
using IMS.Models;


namespace IMS.WEB.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }


        public IActionResult Index()
        {
            var categories = _categoryService.GetALLCategory();
            return View(categories);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryService.AddCategory(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }


        //GET: Category/Edit
        public IActionResult Edit(int id)
        {
            var category = _categoryService.GetCategoryById(id);

            if (category == null) 
            {
                return NotFound();
            }

            return View(category);

        }

        //POST: Category/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryService.UpdateCategory(category);
                return RedirectToAction(nameof(Index));
            }

            return View();


         }

        //Post: Catgory/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {

            var category = _categoryService.GetCategoryById(id);
            if (category == null)
            {
                return NotFound();
            }  
            
            _categoryService.DeleteCategory(category);
            return RedirectToAction(nameof(Index));
            
        }
    }
}
