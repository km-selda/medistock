using MediStock.Models;

namespace MediStock.ViewModels
{
    public class SupplyListViewModel
    {
        public List<MedicalSupply> Supplies { get; set; } = new();
        public string SearchTerm { get; set; } = string.Empty;
        public string SelectedCategory { get; set; } = string.Empty;
        public string SelectedStatus { get; set; } = string.Empty;
        public List<string> Categories { get; set; } = new();
        public int TotalSupplies { get; set; }
        public int LowStockCount { get; set; }
        public int ExpiringOrExpiredCount { get; set; }
    }
}