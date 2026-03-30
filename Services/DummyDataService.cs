using RetailOrderingSystem.Web.Models;

namespace RetailOrderingSystem.Web.Services
{
    public class DummyDataService
    {
        public List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product { Id = 1, Name = "Margherita Pizza", Description = "Classic tomato and mozzarella pizza", Price = 12.99m, Category = "Pizza", Brand = "Dominos", ImageUrl = "https://via.placeholder.com/300x200?text=Margherita", Stock = 15 },
                new Product { Id = 2, Name = "Pepperoni Pizza", Description = "Spicy pepperoni with cheese", Price = 14.99m, Category = "Pizza", Brand = "Dominos", ImageUrl = "https://via.placeholder.com/300x200?text=Pepperoni", Stock = 10 },
                new Product { Id = 3, Name = "Veggie Supreme", Description = "Loaded with fresh vegetables", Price = 13.99m, Category = "Pizza", Brand = "Dominos", ImageUrl = "https://via.placeholder.com/300x200?text=Veggie", Stock = 8 },
                new Product { Id = 4, Name = "BBQ Chicken Pizza", Description = "Grilled chicken with BBQ sauce", Price = 15.99m, Category = "Pizza", Brand = "Dominos", ImageUrl = "https://via.placeholder.com/300x200?text=BBQChicken", Stock = 12 },
                new Product { Id = 5, Name = "Coca-Cola", Description = "Refreshing cold drink", Price = 2.99m, Category = "Cold Drinks", Brand = "Coca-Cola", ImageUrl = "https://via.placeholder.com/300x200?text=Coke", Stock = 50 },
                new Product { Id = 6, Name = "Sprite", Description = "Lemon-lime soft drink", Price = 2.99m, Category = "Cold Drinks", Brand = "Coca-Cola", ImageUrl = "https://via.placeholder.com/300x200?text=Sprite", Stock = 45 },
                new Product { Id = 7, Name = "Fanta", Description = "Orange flavored drink", Price = 2.99m, Category = "Cold Drinks", Brand = "Coca-Cola", ImageUrl = "https://via.placeholder.com/300x200?text=Fanta", Stock = 40 },
                new Product { Id = 8, Name = "Garlic Bread", Description = "Crispy garlic bread with herbs", Price = 6.99m, Category = "Breads", Brand = "BreadTalk", ImageUrl = "https://via.placeholder.com/300x200?text=GarlicBread", Stock = 20 },
                new Product { Id = 9, Name = "Cheese Bread", Description = "Soft bread with melted cheese", Price = 7.99m, Category = "Breads", Brand = "BreadTalk", ImageUrl = "https://via.placeholder.com/300x200?text=CheeseBread", Stock = 15 },
                new Product { Id = 10, Name = "Chocolate Croissant", Description = "Buttery croissant with chocolate", Price = 4.99m, Category = "Breads", Brand = "BreadTalk", ImageUrl = "https://via.placeholder.com/300x200?text=Croissant", Stock = 25 }
            };
        }

        public List<Order> GetOrders()
        {
            return new List<Order>
            {
                new Order
                {
                    Id = 1001,
                    OrderDate = DateTime.Now.AddDays(-2),
                    Status = "Delivered",
                    Total = 25.98m,
                    DeliveryAddress = "123 Main St, City, State 12345",
                    UserId = "user1",
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductId = 1, ProductName = "Margherita Pizza", Price = 12.99m, Quantity = 1 },
                        new OrderItem { ProductId = 5, ProductName = "Coca-Cola", Price = 2.99m, Quantity = 2 }
                    }
                },
                new Order
                {
                    Id = 1002,
                    OrderDate = DateTime.Now.AddDays(-1),
                    Status = "Confirmed",
                    Total = 32.97m,
                    DeliveryAddress = "456 Oak Ave, City, State 67890",
                    UserId = "user1",
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductId = 2, ProductName = "Pepperoni Pizza", Price = 14.99m, Quantity = 1 },
                        new OrderItem { ProductId = 8, ProductName = "Garlic Bread", Price = 6.99m, Quantity = 1 },
                        new OrderItem { ProductId = 6, ProductName = "Sprite", Price = 2.99m, Quantity = 3 }
                    }
                },
                new Order
                {
                    Id = 1003,
                    OrderDate = DateTime.Now,
                    Status = "Pending",
                    Total = 19.98m,
                    DeliveryAddress = "789 Pine Rd, City, State 11111",
                    UserId = "user1",
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductId = 3, ProductName = "Veggie Supreme", Price = 13.99m, Quantity = 1 },
                        new OrderItem { ProductId = 7, ProductName = "Fanta", Price = 2.99m, Quantity = 2 }
                    }
                }
            };
        }

        public List<Coupon> GetCoupons()
        {
            return new List<Coupon>
            {
                new Coupon { Id = 1, Code = "WELCOME10", DiscountPercentage = 10m, MinAmount = 20m, ExpiryDate = DateTime.Now.AddDays(30), IsActive = true },
                new Coupon { Id = 2, Code = "PIZZA20", DiscountPercentage = 20m, MinAmount = 30m, ExpiryDate = DateTime.Now.AddDays(15), IsActive = true },
                new Coupon { Id = 3, Code = "FREEDRINK", DiscountPercentage = 15m, MinAmount = 25m, ExpiryDate = DateTime.Now.AddDays(7), IsActive = true }
            };
        }

        public List<string> GetCategories()
        {
            return new List<string> { "All", "Pizza", "Cold Drinks", "Breads" };
        }

        public List<string> GetBrands()
        {
            return new List<string> { "Dominos", "Coca-Cola", "BreadTalk" };
        }
    }
}
