namespace RetailOrderingSystem.Web.Models
{
    public class CartItemModel
    {
        public Product Product { get; set; } = new();
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
