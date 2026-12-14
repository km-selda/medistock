using MediStock.Services;
using MediStock.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MediStock.Controllers
{
    public class SuppliesController : Controller
    {
        private readonly IMedicalSupplyService _supplyService;

        public SuppliesController(IMedicalSupplyService supplyService)
        {
            _supplyService = supplyService;
        }

        private string GetCurrentRole()
        {
            var role = HttpContext.Session.GetString("CurrentRole");
            if (string.IsNullOrWhiteSpace(role))
            {
                return "Administrator";
            }

            return role;
        }

        // POST: Switch active role for testing.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetRole(string role)
        {
            var allowedRoles = new[] { "Medical Staff", "Inventory Staff", "Administrator" };
            if (allowedRoles.Contains(role))
            {
                HttpContext.Session.SetString("CurrentRole", role);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Show all clinic supplies with optional search and filters.
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, string? category, string? status)
        {
            var viewModel = await _supplyService.GetSuppliesAsync(searchTerm, category, status);
            return View(viewModel);
        }

        // GET: Show form to add a new supply.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new SupplyFormViewModel());
        }

        // POST: Save a new supply if valid.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplyFormViewModel model)
        {
            if (await _supplyService.SupplyCodeExistsAsync(model.SupplyCode))
            {
                ModelState.AddModelError(nameof(model.SupplyCode), "That supply code already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _supplyService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: Load an existing supply into the edit form.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var supply = await _supplyService.GetByIdAsync(id);
            if (supply == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var model = new SupplyFormViewModel
            {
                Id = supply.Id,
                SupplyCode = supply.SupplyCode,
                Name = supply.Name,
                Category = supply.Category,
                Quantity = supply.Quantity,
                MinStock = supply.MinStock,
                ExpirationDate = supply.ExpirationDate
            };

            return View(model);
        }

        // POST: Save changes to an existing supply.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SupplyFormViewModel model)
        {
            if (id != model.Id || !ModelState.IsValid)
            {
                return View(model);
            }

            await _supplyService.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: Show delete confirmation page.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var supply = await _supplyService.GetByIdAsync(id);
            if (supply == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(supply);
        }

        // POST: Delete the supply and return to the list.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _supplyService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: Deduct stock by 1, 5, or a custom amount.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deduct(int id, int amount = 1)
        {
            await _supplyService.DeductAsync(id, amount);
            return RedirectToAction(nameof(Index));
        }

        // GET: Show low-stock reorder requests and expiration warning reports.
        [HttpGet]
        public async Task<IActionResult> Reports()
        {
            var report = await _supplyService.GetReportAsync();
            return View(report);
        }

        // POST: Approve a reorder request and restock the item.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveReorder(int id)
        {
            await _supplyService.ApproveReorderAsync(id);
            return RedirectToAction(nameof(Reports));
        }
    }
}