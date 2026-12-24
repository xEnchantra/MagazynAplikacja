using System.ComponentModel.DataAnnotations;

namespace MagazynAplikacja.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Nalezy podac nazwe kategorii")]
        public string Name { get; set; } = string.Empty;
        public List<Product> Products { get; set; } = new();
    }
}
