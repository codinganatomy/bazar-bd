using BazarBD.Data;
using BazarBD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BazarBD.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(ApplicationDBContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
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

        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.Select(category => new
            {
                category.Id,
                category.Name
            }).ToListAsync();

            ViewBag.Categories = categories;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    product.ImageUrl = "/images/products/" + uniqueFileName;
                }


                product.CreatedDate = DateTime.Now;
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Product created successfully!";
                return RedirectToAction("Index", "Product");
            }

            return View(product);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);

            if(product == null)
            {
                return NotFound();
            }

            var categories = await _context.Categories.Select(category => new
            {
                category.Id,
                category.Name
            }).ToListAsync();

            ViewBag.Categories = categories;

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if(id != product.Id)
            {
                return NotFound();
            }

            if(ModelState.IsValid)
            {
                try
                {
                    //Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        //Delete old image if exists
                        if (!string.IsNullOrEmpty(product.ImageUrl))
                        {
                            string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, product.ImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }


                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                        Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var filestream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(filestream);
                        }

                        product.ImageUrl = "/images/products/" + uniqueFileName;
                    }

                    _context.Update(product);
                    await _context.SaveChangesAsync();

                    TempData["success"] = "Product updated successfully!";
                }
                catch (Exception ex) { 
                    return BadRequest(ex.Message);
                }

                return RedirectToAction("Index", "Product");
            }

            return View(product);
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

            if(product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
