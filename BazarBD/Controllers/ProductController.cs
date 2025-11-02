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
        public async Task<IActionResult> Index()
        {

            var productList = await _context.Products
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();

            return View(productList);
        }
    }
}
