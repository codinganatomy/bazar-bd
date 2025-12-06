using BazarBD.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BazarBD.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDBContext _context;

        public ProductController(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string searchString, int? CategoryId, int page = 1)
        {
            int pageSize = 8;
            var products = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Name.Contains(searchString) || p.Description.Contains(searchString));
            }

            if (CategoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == CategoryId.Value);
            }

            ViewBag.Categories = await _context.Products
                                                .Select(p => p.Category)
                                                .Distinct()
                                                .ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.SelectedCategoryId = CategoryId;

            int totalItems = await products.CountAsync();
            int totalPages = (int) Math.Ceiling(totalItems / (double)pageSize);

            var productList = await products
                .OrderByDescending(p => p.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(productList);
        }
    }
}
