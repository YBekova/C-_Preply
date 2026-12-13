namespace C__Preply;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public string Brand{ get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public double Rating { get; set; }
    public bool HasDiscount { get; set; }
    public int WarrantyMonths { get; set; }

    public Product(int id, string name, string category, string brand, decimal price, int stockQuantity, double rating, bool hasDiscount, int warrantyMonths)
    {
        Id = id;
        Name = name;
        Category = category;
        Brand = brand;
        Price = price;
        StockQuantity = stockQuantity;
        Rating = rating;
        HasDiscount = hasDiscount;
        WarrantyMonths = warrantyMonths;
    }
}