using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductDashboard.Data;
using ProductDashboard.Models;

namespace ProductDashboard.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // Helper: check if logged in via session
        private bool IsLoggedIn() =>
            !string.IsNullOrEmpty(HttpContext.Session.GetString("JWToken"));

        private bool IsAdmin() =>
            HttpContext.Session.GetString("UserRole") == "Admin";

        // GET: /Product
        public async Task<IActionResult> Index(string? search, string? category, int page = 1)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var products = _context.Products.AsQueryable();

            // Search & Filter
            if (!string.IsNullOrEmpty(search))
                products = products.Where(p => p.Name.Contains(search));

            if (!string.IsNullOrEmpty(category))
                products = products.Where(p => p.Category.Contains(category));

            // Pagination
            int pageSize  = 5;
            int totalItems = await products.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var items = await products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages  = totalPages;
            ViewBag.Search      = search;
            ViewBag.Category    = category;
            ViewBag.IsAdmin     = IsAdmin();
            ViewBag.UserEmail   = HttpContext.Session.GetString("UserEmail");
            ViewBag.UserRole    = HttpContext.Session.GetString("UserRole");

            return View(items);
        }

        // GET: /Product/Create
        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsAdmin())    return Forbid();

            return View();
        }

        // POST: /Product/Create
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsAdmin())    return Forbid();

            if (!ModelState.IsValid)
                return View(product);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Product added successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Product/Edit/1
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsAdmin())    return Forbid();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: /Product/Edit/1
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsAdmin())    return Forbid();

            if (id != product.Id) return BadRequest();
            if (!ModelState.IsValid) return View(product);

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Product updated successfully!";
            return RedirectToAction("Index");
        }

        // POST: /Product/Delete/1
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsAdmin())    return Forbid();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Product deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}