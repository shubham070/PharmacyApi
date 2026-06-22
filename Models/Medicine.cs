using System;
using System.ComponentModel.DataAnnotations;

namespace PharmacyApi.Models
{
    public class Medicine
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string FullName { get; set; }

        public string Notes { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue)]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        public string Brand { get; set; }
    }
}
