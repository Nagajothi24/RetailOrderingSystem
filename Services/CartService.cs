using RetailOrderingSystem.Web.Models;

namespace RetailOrderingSystem.Web.Services
{
    public class CartService
    {
        private List<CartItemModel> _items = new();

        public event Action? OnCartChanged;

        public void AddItem(Product product)
        {
            var existingItem = _items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity++;
                existingItem.TotalPrice = existingItem.Quantity * product.Price;
            }
            else
            {
                _items.Add(new CartItemModel
                {
                    Product = product,
                    Quantity = 1,
                    TotalPrice = product.Price
                });
            }
            OnCartChanged?.Invoke();
        }

        public void RemoveItem(int productId)
        {
            var item = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (item != null)
            {
                _items.Remove(item);
                OnCartChanged?.Invoke();
            }
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var item = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (item != null && quantity > 0)
            {
                item.Quantity = quantity;
                item.TotalPrice = quantity * item.Product.Price;
                OnCartChanged?.Invoke();
            }
        }

        public List<CartItemModel> GetItems()
        {
            return _items.ToList();
        }

        public decimal GetTotal()
        {
            return _items.Sum(item => item.TotalPrice);
        }

        public int Count
        {
            get { return _items.Sum(item => item.Quantity); }
        }

        public void ClearCart()
        {
            _items.Clear();
            OnCartChanged?.Invoke();
        }
    }
}
