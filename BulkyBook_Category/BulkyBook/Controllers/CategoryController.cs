using BulkyBook.Data;
using BulkyBook.Models;
using Microsoft.AspNetCore.Mvc;

namespace BulkyBook.Controllers
{
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<Category> objCategoryList = _context.Categories;   //.ToList();
            return View(objCategoryList);
        }
        [HttpGet]
        // [ValidateAntiForgeryToken] //validate token on all post reqest
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        // [ValidateAntiForgeryToken] //validate token on all post reqest
        public IActionResult Create(Category obj)
        {
            if (obj.Name == obj.DisplayOrder.ToString())
            {
                ModelState.AddModelError("CustomError", "The Display order can't be same to name");
            }
            if (ModelState.IsValid)
            {
                _context.Categories.Add(obj);
                _context.SaveChanges();
                TempData["success"] = "Created Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                return View(obj);
            }
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null && id == 0)
            {
                return NotFound();
            }
            var objCategoryDb = _context.Categories.Find(id);
            if (objCategoryDb == null)
                return NotFound();


            return View(objCategoryDb);

        }

        [HttpPost]
        [ValidateAntiForgeryToken] //validate token on all post reqest
        public IActionResult Edit(Category obj)
        {
            if (obj.Name == obj.DisplayOrder.ToString())
            {
                ModelState.AddModelError("CustomError", "The Display order can't be same to name");
            }
            if (ModelState.IsValid)
            {
                _context.Categories.Update(obj);
                _context.SaveChanges();
                TempData["success"] = "Updated Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                return View(obj);
            }
        }
        [HttpPost]
       // [ValidateAntiForgeryToken] //validate token on all post reqest
        public bool Delete(int? id)
        {
            bool flag = false;
            if (id == null && id == 0)
            {
                return flag;
            }
            else
            {
                var obj = _context.Categories.Find(id);
                _context.Categories.Remove(obj);
                _context.SaveChanges();
                flag = true;
            }
            return flag;

        }
    }
}
