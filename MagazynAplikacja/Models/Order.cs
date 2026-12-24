using System.ComponentModel.DataAnnotations;

namespace MagazynAplikacja.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        [Required(ErrorMessage = "Podaj imie klienta")]
        public string CustomerName { get; set; } = string.Empty;
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}
