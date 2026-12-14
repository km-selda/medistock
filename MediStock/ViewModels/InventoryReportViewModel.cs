using MediStock.Models;

namespace MediStock.ViewModels
{
    public class InventoryReportViewModel
    {
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
        public List<MedicalSupply> LowStockItems { get; set; } = new();
        public List<MedicalSupply> ExpiringSoonItems { get; set; } = new();
        public List<MedicalSupply> ExpiredItems { get; set; } = new();
    }
}