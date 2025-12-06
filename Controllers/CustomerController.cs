using DFA_EF_COREMVC.Models;
using DFA_EF_COREMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DFA_EF_COREMVC.Controllers
{
    public class CustomerController : Controller
    {
        private readonly MyDbContext _context;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(MyDbContext context, ILogger<CustomerController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Customer
        public async Task<IActionResult> Index()
        {
            var list = await _context.Customers.AsNoTracking().Where(x => x.IsActive == true).OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View(list);
        }

        // GET: /Customer/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null) return NotFound();

            var vm = new CustomerVM
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                IsActive = entity.IsActive
            };
            return View(vm);
        }

        // POST: /Customer/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerVM vm)
        {
            if (!ModelState.IsValid)
            {
                // re-render view with validation messages
                return View(vm);
            }

            var entity = await _context.Customers.FindAsync(vm.Id);
            if (entity == null) return NotFound();

            // Map VM -> entity
            entity.Name = vm.Name;
            entity.Email = vm.Email;
            entity.IsActive = vm.IsActive;

            try
            {
                _context.Update(entity);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Customer saved";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error saving customer id {Id}", vm.Id);
                ModelState.AddModelError("", "Unable to save changes.");
                return View(vm);
            }
        }

        // GET: /Customer/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CustomerVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = new Customer
            {
                Name = vm.Name,
                Email = vm.Email,
                IsActive = vm.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(entity);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Soft Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                return NotFound();

            customer.IsActive = false;

            _context.Update(customer);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
