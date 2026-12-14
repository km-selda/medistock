using System.ComponentModel.DataAnnotations;

namespace MediStock.ViewModels
{
    public class SupplyFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Supply code is required.")]
        [StringLength(30)]
        [Display(Name = "Supply Code")]
        public string SupplyCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Supply name is required.")]
        [StringLength(100)]
        [Display(Name = "Supply Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Range(0, 1000)]
        public int Quantity { get; set; }

        [Range(0, 250)]
        [Display(Name = "Low Stock Alert")]
        public int MinStock { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Expiration Date")]
        public DateTime ExpirationDate { get; set; } = DateTime.Today.AddYears(1);
    }
}