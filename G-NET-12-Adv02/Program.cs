namespace G_NET_12_Adv02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Online Store Order Processing
            //  Product Catalog
            List<Product> catalog = new()
        {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };

            // ===============================
            // ✅ Task 01: Smart Search
            // ===============================

            PrintProducts("Electronics",
                SearchProducts(catalog, p => p.Category == "Electronics"));

            PrintProducts("Under $50",
                SearchProducts(catalog, p => p.Price < 50));

            PrintProducts("In Stock",
                SearchProducts(catalog, p => p.Stock > 0));

            PrintProducts("Clothing Under $100",
                SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));


            // ===============================
            // ✅ Task 03.1: Reports
            // ===============================

            Console.WriteLine("\n--- Short Report ---");
            PrintReport(catalog, p =>
                Console.WriteLine($"{p.Name} - ${p.Price}")
            );

            Console.WriteLine("\n--- Detailed Report ---");
            PrintReport(catalog, p =>
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}")
            );

            // ===============================
            // ✅ Task 03.2: Transform
            // ===============================

            Console.WriteLine("\n--- Summary List ---");
            var summary = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (var item in summary)
                Console.WriteLine(item);

            Console.WriteLine("\n--- Price Labels ---");
            var labels = TransformProducts(catalog, p =>
                new { p.Name, Label = p.Price > 100 ? "Expensive!" : "Affordable" });

            foreach (var item in labels)
                Console.WriteLine($"{item.Name}: {item.Label}");

            // ===============================
            // ✅ Task 03.3: Low Stock
            // ===============================

            Console.WriteLine("\n--- Low-Stock Alert ---");
            var lowStock = FilterProducts(catalog, p => p.Stock < 20);

            foreach (var p in lowStock)
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }

            // ===============================
            // METHODS
            // ===============================

            // Func → used for flexible filtering
            static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
            {
                List<Product> result = new();
                foreach (var p in products)
                    if (filter(p)) result.Add(p);
                return result;
            }

            // Action → used for printing (no return)
            static void PrintReport(List<Product> products, Action<Product> printer)
            {
                foreach (var p in products)
                    printer(p);
            }

            // Func → used for transforming data
            static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transformer)
            {
                List<T> result = new();
                foreach (var p in products)
                    result.Add(transformer(p));
                return result;
            }

            // Predicate → used for filtering (true/false)
            static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
            {
                List<Product> result = new();
                foreach (var p in products)
                    if (condition(p)) result.Add(p);
                return result;
            }

            // Helper printer
            static void PrintProducts(string title, List<Product> products)
            {
                Console.WriteLine($"\n--- {title} ---");
                foreach (var p in products)
                    Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
            #endregion
        }
    }
}
