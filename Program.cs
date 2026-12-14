using C__Preply;

List<Product> products = new List<Product>()
{
    new Product(1, "Macbook", "Laptop", "Apple", 30000m, 6, 4, false, 12),
    new Product(2, "iPhone 15", "Smartphone", "Apple", 12000m, 15, 5, true, 24),
    new Product(3, "Galaxy S24", "Smartphone", "Samsung", 1000000m, 10, 5, true, 12),
    new Product(4, "ThinkPad", "Laptop", "Lenovo", 1500000m, 8, 3, false, 24),
    new Product(5, "Odyssey G5", "Monitor", "Samsung", 350m, 20, 4, true, 12),
    new Product(6, "UltraGear", "Monitor", "LG", 500m, 4, 2, false, 12),
    new Product(7, "iPhone 13", "Smartphone", "Apple", 700m, 12, 4, true, 12),
    new Product(8, "Galaxy A54", "Smartphone", "Samsung", 450m, 7, 1, false, 24),
    new Product(9, "UltraSharp", "Monitor", "Dell", 600m, 30, 5, true, 12),
    new Product(10, "ROG Strix", "Laptop", "Asus", 22000m, 3, 4, false, 36),
    new Product(11, "Inspiron", "Laptop", "Dell", 85000m, 0, 0, true, 24),
    new Product(12, "ProArt", "Monitor", "Asus", 800m, 18, 3, false, 6)
};
void ShowProductInfo(List<Product> products)
{
    if (!products.Any())
    {
        Console.WriteLine("No products found");
        return;
    }

    foreach (var product in products)
    {
        Console.WriteLine($"Name: {product.Name}, " +
                          $"Brand: {product.Brand}, " +
                          $"Price: {product.Price}, " +
                          $"Stock left: {product.StockQuantity}, " +
                          $"Price: {product.Price}. ");
    }
}

Console.WriteLine("1. Products in stock: ");
List<Product> inStock = products.Where(product => product.StockQuantity > 0).ToList();
ShowProductInfo(inStock);

Console.WriteLine("\n2. Laptops for less than 30000: ");
List<Product> cheaplaptops = products
    .Where(product => product.Category == "Laptop" && 
                      product.Price < 30000m)
    .ToList();

ShowProductInfo(cheaplaptops);

Console.WriteLine("\n3. Products with rating 4 and above and discount: ");
List<Product> discountAndRatingproducts = products
    .Where(product => product.Rating >= 4 && 
                      product.HasDiscount == true)
    .ToList();

ShowProductInfo(discountAndRatingproducts);

Console.WriteLine("\n4. Show products by brands: ");
Console.Write("Enter the brand name: ");
var brand = Console.ReadLine() ?? "";
List<Product> searchBrands = products
    .Where(product => product.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase))
    .ToList();
    
ShowProductInfo(searchBrands);

Console.WriteLine("\n5. Search by price range:");

Console.Write("Enter minimum price: ");
var isMinValid = decimal.TryParse(Console.ReadLine(), out decimal minPrice);

Console.Write("Enter maximum price: ");
var isMaxValid = decimal.TryParse(Console.ReadLine(), out decimal maxPrice);

if (isMinValid && isMaxValid && minPrice >= 0 && minPrice <= maxPrice)
{
    List<Product> productsByPrice = products
        .Where(product => product.Price >= minPrice &&
                          product.Price <= maxPrice)
        .ToList();

    ShowProductInfo(productsByPrice);
}
else
{
    Console.WriteLine("Invalid price range!");
}

Console.WriteLine("\n6. Available products with 2 year warranty and high rating:");

List<Product> warrantyProducts = products
    .Where(product => product.StockQuantity > 0 &&
                      product.WarrantyMonths >= 24 &&
                      product.Rating >= 4.5)
    .ToList();

ShowProductInfo(warrantyProducts);

Console.WriteLine("\n7. Smartphones or monitors with low stock:");

List<Product> lowStockProducts = products
    .Where(product => (product.Category == "Smartphone" ||
                       product.Category == "Monitor") &&
                      product.StockQuantity < 5 &&
                      product.StockQuantity >= 0)
    .ToList();

ShowProductInfo(lowStockProducts);