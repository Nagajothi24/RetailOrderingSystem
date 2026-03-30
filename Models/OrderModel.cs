namespace RetailOrderingSystem.Web.Models
{
    public class OrderModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public List<CartItemModel> Items { get; set; } = new();
        public decimal Total { get; set; }
        public string Status { get; set; } = "Pending";
        public string DeliveryAddress { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "Cash on Delivery";
    }
}
