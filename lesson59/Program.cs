using Microsoft.EntityFrameworkCore;

namespace lesson59
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*List<Product> products = new List<Product>
            {
                new Product { Name = "Laptop", Price = 999.99m },
                new Product { Name = "Smartphone", Price = 499.99m },
                new Product { Name = "Tablet", Price = 299.99m },
                new Product { Name = "Monitor", Price = 199.99m },
                new Product { Name = "Keyboard", Price = 49.99m }
            };

            using (ApplicationContext db = new ApplicationContext())
            {
                db.Products.AddRange(products);
                db.SaveChanges();
            }*/

            OrderService.CreateOrder(1);
            OrderService.CreateOrder(2);
            Console.WriteLine(OrderService.ViewOrder(1));
            Console.WriteLine(OrderService.ViewOrder(2));
            OrderService.RemoveOrder(1);
        }
    }
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public int ProductId { get; set; }
    }

    class ApplicationContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Shop;Trusted_Connection=True;");
        }
    }

    static class OrderService
    {
        public static void CreateOrder(int productId)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                if(!db.Products.Any(p => p.Id == productId))
                    throw new ArgumentException("Product not found");

                var order = new Order { ProductId = productId };
                db.Orders.Add(order);
                db.SaveChanges();
            }
        }

        public static void RemoveOrder(int orderId)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order != null)
                {
                    db.Orders.Remove(order);
                    db.SaveChanges();
                }
            }
        }

        public static string ViewOrder(int orderId)
        {
            string result = "";
            using (ApplicationContext db = new ApplicationContext())
            {
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order != null)
                {
                    var product = db.Products.FirstOrDefault(p => p.Id == order.ProductId);
                    result += $"""
                        orderId - {order.Id},
                        orderDate - {order.OrderDate},
                        productId - {order.ProductId}:
                        productName - {product?.Name},
                        productPrice - {product?.Price}
                        """;
                }
            }
            return result;
        }
    }
}
