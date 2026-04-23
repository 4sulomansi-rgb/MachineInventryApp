using System.ComponentModel.DataAnnotations;

namespace MedicineInventoryApp.DTOs
{
    public class CreateMedicineDto
    {
        [Required]
        public string FullName { get; set; }

        public string Notes { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, 999999)]
        public decimal Price { get; set; }

        [Required]
        public string Brand { get; set; }
    }
}