using MediStock.Models;
using MediStock.ViewModels;

namespace MediStock.Services
{
    public interface IMedicalSupplyService
    {
        Task<SupplyListViewModel> GetSuppliesAsync(string? searchTerm, string? category = null, string? status = null);
        Task<MedicalSupply?> GetByIdAsync(int id);
        Task<bool> SupplyCodeExistsAsync(string supplyCode);
        Task CreateAsync(SupplyFormViewModel model);
        Task<bool> UpdateAsync(SupplyFormViewModel model);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeductAsync(int id, int amount = 1);
        Task<InventoryReportViewModel> GetReportAsync();
        Task<bool> ApproveReorderAsync(int id);
    }
}