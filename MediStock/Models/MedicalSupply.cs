using System.ComponentModel.DataAnnotations;

namespace MediStock.Models
{
    public class MedicalSupply
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Supply Code")]
        public string SupplyCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Supply Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Range(0, 1000)]
        public int Quantity { get; set; }

        [Range(0, 250)]
        [Display(Name = "Low Stock Alert")]
        public int MinStock { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Expiration Date")]
        public DateTime ExpirationDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}