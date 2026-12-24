using System.ComponentModel.DataAnnotations;

namespace MagazynAplikacja.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        [Range(1, 1000, ErrorMessage = "Ilosc musi byc rowna co najmniej 1")]
        public int Quantity { get; set; }
    }
}
