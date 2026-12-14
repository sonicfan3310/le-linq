using System.Net.Http.Headers;

internal class Program
{
    private static void Main(string[] args)
    {
        {
            var products = new List<Product>
            {
                new() { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200 },
                new() { Id = 2, Name = "Mouse", Category = "Electronics", Price = 25 },
                new() { Id = 3, Name = "Chair", Category = "Furniture", Price = 150 },
                new() { Id = 4, Name = "Table", Category = "Furniture", Price = 300 },
                new() { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 80 },
                new() { Id = 6, Name = "Monitor", Category = "Electronics", Price = 400 }
            };

            var orders = new List<Order>
            {
                new() { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
                new() { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 2 },
                new() { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 4 },
                new() { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
                new() { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 1 },
                new() { Id = 6, CustomerName = "John", ProductId = 6, Quantity = 2 },
                new() { Id = 7, CustomerName = "Alex", ProductId = 2, Quantity = 3 }
            };

            List<Product> expensiveProducts = new List<Product>();
            expensiveProducts = products.Where(x => x.Price > 100).OrderByDescending(x => x.Price).ToList();
            Console.WriteLine(string.Join(", ", expensiveProducts.Select(x => $"{x.Name} ({x.Price})")));

            List<string> result = new List<string>();
            result = products.OrderBy(x => x.Name).Select(x => x.Name).ToList();
            Console.WriteLine(string.Join(", ", result));

            result = orders.Select(x => x.CustomerName).Distinct().ToList();
            Console.WriteLine(string.Join(", ", result));

            result = products.GroupBy(x => x.Category).Select(g => $"{g.Key}: {g.Count()}, {g.Average(x => x.Price)}").ToList();
            Console.WriteLine(string.Join("\n", result));

            result = orders.Join(products, o => o.ProductId, p => p.Id, (o, p) => $"{o.CustomerName} - {p.Name}, {o.Quantity}, {p.Price * o.Quantity}").ToList();
            Console.WriteLine(string.Join("\n", result));
        }
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
