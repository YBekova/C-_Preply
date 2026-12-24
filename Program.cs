using C__Preply;

var products = new List<Product>
{
    new Product(1, "Nova", "Laptop", 30000m, 3, ["work", "premium"]),
    new Product(2, "Air", "Laptop", 25000m, 0, ["light"]),
    new Product(3, "Core", "Laptop", 25000m, 4, ["work"]),
    new Product(4, "View", "Monitor", 8000m, 2, ["office"]),
    new Product(5, "Pixel", "Phone", 18000m, 5, ["camera", "premium"]),
    new Product(6, "Beam", "Monitor", 8000m, 1, ["office", "light"])
};

var pageSize = 2;
var pages = (products.Count + pageSize - 1) / pageSize;

Console.WriteLine($"Enter page number (1-{pages}):");
var tryParsePage = int.TryParse(Console.ReadLine(), out var page);
if (!tryParsePage || page < 1 || page > pages)
{
    Console.WriteLine("Invalid page number! ");
    return;
}

var start = (page - 1) * pageSize;

var pageItems = products
    .OrderBy(x => x.Price)
    .ThenBy(x => x.Id)
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .Select((x, i) => $"{start + i + 1}. {x.Name}")
    .ToList();

foreach (var item in pageItems)
{
    Console.WriteLine(item);
}

var tags = products
    .SelectMany(x => x.Tags)
    .Distinct()
    .ToList();

foreach (var tag in tags)
{
    Console.WriteLine(tag);
}

var stockValue = products.Sum(x => x.StockQuantity * x.Price);
Console.WriteLine($"Total stock value: {stockValue}");

var averagePrice = products.Average(x => x.Price);
Console.WriteLine($"Average product price: {averagePrice}");

