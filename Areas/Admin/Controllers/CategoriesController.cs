using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    public class CategoriesController : AdminBaseController
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: /Admin/Categories
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();
            return View(categories);
        }

        // GET: /Admin/Categories/Create
        public async Task<IActionResult> Create()
        {
            await PopulateParentsAsync();
            return View(new Category());
        }

        // POST: /Admin/Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                await PopulateParentsAsync(selectedId: category.ParentId);
                return View(category);
            }

            await _categoryService.CreateAsync(category);
            TempData["AdminMessage"] = $"Category \"{category.Name}\" created.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Categories/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();
            await PopulateParentsAsync(excludeId: id, selectedId: category.ParentId);
            return View(category);
        }

        // POST: /Admin/Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category)
        {
            if (!ModelState.IsValid)
            {
                await PopulateParentsAsync(excludeId: category.Id, selectedId: category.ParentId);
                return View(category);
            }

            await _categoryService.UpdateAsync(category);
            TempData["AdminMessage"] = $"Category \"{category.Name}\" updated.";
            return RedirectToAction(nameof(Index));
        }

        // Provides the list of possible parent (main) categories for the dropdown.
        private async Task PopulateParentsAsync(int? excludeId = null, int? selectedId = null)
        {
            var mains = (await _categoryService.GetAllAsync())
                .Where(c => c.ParentId == null && c.Id != excludeId)
                .OrderBy(c => c.Name)
                .ToList();

            ViewBag.ParentCategories = new SelectList(mains, "Id", "Name", selectedId);
        }

        // POST: /Admin/Categories/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _categoryService.DeleteAsync(id);
            TempData["AdminMessage"] = ok
                ? "Category deleted."
                : "Cannot delete: this category still has products.";
            return RedirectToAction(nameof(Index));
        }
    }
}
