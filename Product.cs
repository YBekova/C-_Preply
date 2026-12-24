namespace C__Preply;

public class Product
{
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public List<string> Tags { get; set; } = [];
        
        public Product(int id, string name, string category, decimal price, int stockQuantity, List<string> tags)
        {
                Id = id;
                Name = name;
                Category = category;
                Price = price;
                StockQuantity = stockQuantity;
                Tags = tags;
        }
    
}