using System.ComponentModel.DataAnnotations;

namespace MagazynAplikacja.Models
{
    public class Product
    {
        public int Id { get; set;  }
        [Required(ErrorMessage = "Nalezy podac nazwe produktu")]
        public string Name { get; set; } = string.Empty;
        [Range(0.01, 100000, ErrorMessage = "Nalezy ustawic cene wieksza niz 0")]
        public decimal Price { get; set; }
        [Range(0,10000, ErrorMessage = "Nalezy podac nieujemna ilosc przedmiotow")]
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
