using MediStock.Data;
using MediStock.Models;
using MediStock.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MediStock.Services
{
    public class MedicalSupplyService : IMedicalSupplyService
    {
        private readonly AppDbContext _context;

        public MedicalSupplyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SupplyListViewModel> GetSuppliesAsync(string? searchTerm, string? category = null, string? status = null)
        {
            var query = _context.Supplies.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(s => s.Name.Contains(term) ||
                                         s.SupplyCode.Contains(term) ||
                                         s.Category.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                var selectedCategory = category.Trim();
                query = query.Where(s => s.Category == selectedCategory);
            }

            var supplies = await query
                .OrderBy(s => s.Name)
                .ToListAsync();

            var today = DateTime.Today;
            var warningCutoff = today.AddDays(30);

            if (!string.IsNullOrWhiteSpace(status))
            {
                supplies = status switch
                {
                    "LowStock" => supplies.Where(s => s.Quantity <= s.MinStock).ToList(),
                    "ExpiringSoon" => supplies.Where(s => s.ExpirationDate.Date >= today && s.ExpirationDate.Date <= warningCutoff).ToList(),
                    "Expired" => supplies.Where(s => s.ExpirationDate.Date < today).ToList(),
                    "OK" => supplies.Where(s => s.Quantity > s.MinStock && s.ExpirationDate.Date > warningCutoff).ToList(),
                    _ => supplies
                };
            }

            var categories = await _context.Supplies
                .Select(s => s.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var lowStockCount = supplies.Count(s => s.Quantity <= s.MinStock);
            var expiringOrExpiredCount = supplies.Count(s => s.ExpirationDate.Date <= warningCutoff);

            return new SupplyListViewModel
            {
                Supplies = supplies,
                SearchTerm = searchTerm ?? string.Empty,
                SelectedCategory = category ?? string.Empty,
                SelectedStatus = status ?? string.Empty,
                Categories = categories,
                TotalSupplies = supplies.Count,
                LowStockCount = lowStockCount,
                ExpiringOrExpiredCount = expiringOrExpiredCount
            };
        }

        public async Task<MedicalSupply?> GetByIdAsync(int id)
        {
            return await _context.Supplies.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> SupplyCodeExistsAsync(string supplyCode)
        {
            var code = supplyCode.Trim();
            return await _context.Supplies.AnyAsync(s => s.SupplyCode == code);
        }

        public async Task CreateAsync(SupplyFormViewModel model)
        {
            var supply = new MedicalSupply
            {
                SupplyCode = model.SupplyCode.Trim(),
                Name = model.Name.Trim(),
                Category = model.Category.Trim(),
                Quantity = model.Quantity,
                MinStock = model.MinStock,
                ExpirationDate = model.ExpirationDate
            };

            _context.Supplies.Add(supply);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(SupplyFormViewModel model)
        {
            var supply = await _context.Supplies.FirstOrDefaultAsync(s => s.Id == model.Id);
            if (supply == null)
            {
                return false;
            }

            supply.SupplyCode = model.SupplyCode.Trim();
            supply.Name = model.Name.Trim();
            supply.Category = model.Category.Trim();
            supply.Quantity = model.Quantity;
            supply.MinStock = model.MinStock;
            supply.ExpirationDate = model.ExpirationDate;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var supply = await _context.Supplies.FirstOrDefaultAsync(s => s.Id == id);
            if (supply == null)
            {
                return false;
            }

            _context.Supplies.Remove(supply);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeductAsync(int id, int amount = 1)
        {
            var supply = await _context.Supplies.FirstOrDefaultAsync(s => s.Id == id);
            if (supply == null)
            {
                return false;
            }

            if (amount < 1)
            {
                amount = 1;
            }

            supply.Quantity -= amount;
            if (supply.Quantity < 0)
            {
                supply.Quantity = 0;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<InventoryReportViewModel> GetReportAsync()
        {
            var supplies = await _context.Supplies
                .OrderBy(s => s.Name)
                .ToListAsync();

            var today = DateTime.Today;
            var warningCutoff = today.AddDays(30);

            return new InventoryReportViewModel
            {
                GeneratedAt = DateTime.Now,
                LowStockItems = supplies
                    .Where(s => s.Quantity <= s.MinStock)
                    .ToList(),
                ExpiringSoonItems = supplies
                    .Where(s => s.ExpirationDate.Date >= today && s.ExpirationDate.Date <= warningCutoff)
                    .ToList(),
                ExpiredItems = supplies
                    .Where(s => s.ExpirationDate.Date < today)
                    .ToList()
            };
        }

        public async Task<bool> ApproveReorderAsync(int id)
        {
            var supply = await _context.Supplies.FirstOrDefaultAsync(s => s.Id == id);
            if (supply == null)
            {
                return false;
            }

            var targetStock = supply.MinStock > 0 ? supply.MinStock * 2 : 10;
            var reorderAmount = targetStock - supply.Quantity;
            if (reorderAmount < 1)
            {
                reorderAmount = 10;
            }

            supply.Quantity += reorderAmount;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}