namespace MagazynAplikacja.Models
{
    public class OrderProductItemViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool Selected { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class OrderCreateViewModel
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = "";
        public List<OrderProductItemViewModel> Products { get; set; } = new();
    }
}
