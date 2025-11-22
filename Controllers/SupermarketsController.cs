using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _6lab.Data;
using _6lab.Models;

namespace _6lab.Controllers
{
    public class SupermarketsController : Controller
    {
        private readonly ShoppingContext _context;

        public SupermarketsController(ShoppingContext context)
        {
            _context = context;
        }

        // GET: Supermarkets
        // GET: Supermarkets
        public async Task<IActionResult> Index(int? pageNumber)
        {
            int pageSize = 3; // Кількість записів на одній сторінці
            int pageIndex = pageNumber ?? 1; // Якщо номер сторінки не вказано, беремо першу

            var supermarkets = _context.Supermarkets.AsQueryable();

            // Рахуємо загальну кількість, щоб знати, чи є наступна сторінка
            int count = await supermarkets.CountAsync();

            // Отримуємо потрібну частину даних
            var items = await supermarkets.OrderBy(s => s.Name) // Сортування обов'язкове перед пагінацією
                                          .Skip((pageIndex - 1) * pageSize)
                                          .Take(pageSize)
                                          .ToListAsync();

            // Передаємо інформацію про сторінки у View
            ViewBag.HasPreviousPage = pageIndex > 1;
            ViewBag.HasNextPage = pageIndex < (int)Math.Ceiling(count / (double)pageSize);
            ViewBag.PageIndex = pageIndex;

            return View(items);
        }

        // GET: Supermarkets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Supermarkets == null)
            {
                return NotFound();
            }

            var supermarket = await _context.Supermarkets
                .FirstOrDefaultAsync(m => m.Id == id);
            if (supermarket == null)
            {
                return NotFound();
            }

            return View(supermarket);
        }

        // GET: Supermarkets/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Address")] Supermarket supermarket)
        {
            ModelState.Remove("Orders");

            if (ModelState.IsValid)
            {
                _context.Add(supermarket);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(supermarket);
        }

        // GET: Supermarkets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Supermarkets == null)
            {
                return NotFound();
            }

            var supermarket = await _context.Supermarkets.FindAsync(id);
            if (supermarket == null)
            {
                return NotFound();
            }
            return View(supermarket);
        }

        // POST: Supermarkets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Address")] Supermarket supermarket)
        {
            if (id != supermarket.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(supermarket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SupermarketExists(supermarket.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(supermarket);
        }

        // GET: Supermarkets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Supermarkets == null)
            {
                return NotFound();
            }

            var supermarket = await _context.Supermarkets
                .FirstOrDefaultAsync(m => m.Id == id);
            if (supermarket == null)
            {
                return NotFound();
            }

            return View(supermarket);
        }

        // POST: Supermarkets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Supermarkets == null)
            {
                return Problem("Entity set 'ShoppingContext.Supermarkets'  is null.");
            }
            var supermarket = await _context.Supermarkets.FindAsync(id);
            if (supermarket != null)
            {
                _context.Supermarkets.Remove(supermarket);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SupermarketExists(int id)
        {
          return (_context.Supermarkets?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
