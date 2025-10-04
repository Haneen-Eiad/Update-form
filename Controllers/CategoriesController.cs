using Microsoft.AspNetCore.Mvc;
using session1.Data;
using session1.Migrations;
using session1.Models;

namespace session1.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        public ViewResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }

        public ViewResult Detailes(int id) {
            var category = context.Categories.Find(id);

            return View("Detailes", category);
        }
        public ViewResult Create()
        {
            return View("Create",new Category());
        }

        public IActionResult Store(Category requset)
        { if (ModelState.IsValid)
            { 
                context.Categories.Add(requset);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create", requset);
        }
        public RedirectToActionResult Delete(int id) { 
            var category = context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();
            return RedirectToAction("Index"); 
        }
        // 👉 Show edit form
        public ViewResult Edit(int id)
        {
            var category = context.Categories.Find(id);
            return View("Edit", category);
        }

        // 👉 Handle edit form submission
        [HttpPost]
        public IActionResult Update(Category request)
        {
            if (ModelState.IsValid)
            {
                var category = context.Categories.Find(request.id);
                category.name = request.name;
                category.description = request.description;

                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Edit", request);
        }

    }
}
