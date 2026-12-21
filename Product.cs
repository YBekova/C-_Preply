namespace C__Preply;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "default name";
    public string Category { get; set; } = "default category";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public List<string> Tags { get; set; } = [];
    
    public ProductReport ToReport()
    {
        return new ProductReport
        {
            Name = Name,
            Total = Price * StockQuantity
        };
    }
}

public class ProductReport
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Total { get; set; }
}
