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
    public class OrdersController : Controller
    {
        private readonly ShoppingContext _context;

        public OrdersController(ShoppingContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? id)
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Supermarket)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            if (id != null)
            {
                ViewBag.SelectedOrderId = id;
                var selectedOrder = orders.FirstOrDefault(o => o.Id == id);
                if (selectedOrder != null)
                {
                    ViewBag.OrderDetails = selectedOrder.OrderDetails;
                }
            }

            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Supermarket)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "LastName");
            ViewData["SupermarketId"] = new SelectList(_context.Supermarkets, "Id", "Name");
            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,OrderDate,CustomerId,SupermarketId")] Order order)
        {
            // Вимикаємо перевірку для навігаційних властивостей, щоб дало створити замовлення
            ModelState.Remove("Customer");
            ModelState.Remove("Supermarket");
            ModelState.Remove("OrderDetails");

            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "LastName", order.CustomerId);
            ViewData["SupermarketId"] = new SelectList(_context.Supermarkets, "Id", "Name", order.SupermarketId);
            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "LastName", order.CustomerId);
            ViewData["SupermarketId"] = new SelectList(_context.Supermarkets, "Id", "Name", order.SupermarketId);
            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,OrderDate,CustomerId,SupermarketId")] Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Customer");
            ModelState.Remove("Supermarket");
            ModelState.Remove("OrderDetails");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "LastName", order.CustomerId);
            ViewData["SupermarketId"] = new SelectList(_context.Supermarkets, "Id", "Name", order.SupermarketId);
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Supermarket)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Orders == null)
            {
                return Problem("Entity set 'ShoppingContext.Orders' is null.");
            }
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            return (_context.Orders?.Any(e => e.Id == id)).GetValueOrDefault();
        }

        // ---------------------------------------------------------
        // НОВІ МЕТОДИ ДЛЯ ДОДАВАННЯ ТОВАРІВ (КОШИК)
        // ---------------------------------------------------------

        // GET: Orders/AddProduct?orderId=5
        public IActionResult AddProduct(int orderId)
        {
            ViewBag.OrderId = orderId;

            // Формуємо список: "Назва - Ціна"
            ViewData["ProductId"] = new SelectList(_context.Products.Select(p => new {
                Id = p.Id,
                Info = p.Name + " - " + p.Price + " UAH"
            }), "Id", "Info");

            return View();
        }

        // POST: Orders/AddProduct
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct([Bind("OrderId,ProductId,Quantity")] OrderDetail orderDetail)
        {
            ModelState.Remove("Order");
            ModelState.Remove("Product");

            if (ModelState.IsValid)
            {
                _context.OrderDetails.Add(orderDetail);
                await _context.SaveChangesAsync();
                
                return RedirectToAction(nameof(Index), new { id = orderDetail.OrderId });
            }

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", orderDetail.ProductId);
            ViewBag.OrderId = orderDetail.OrderId;
            return View(orderDetail);
        }
    }
}