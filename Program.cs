using C__Preply;

var products = new List<Product>()
{
    new()
    {
        Id = 1, Name = "Laptop", Category = "Electronics", Price = 1299.99m, StockQuantity = 15,
        Tags = ["portable", "work", "tech"]
    },
    new()
    {
        Id = 1, Name = "Laptop", Category = "Electronics", Price = 1299.99m, StockQuantity = 15,
        Tags = ["portable", "work", "tech"]
    },
    new()
    {
        Id = 2, Name = "Smartphone", Category = "Electronics", Price = 899.50m, StockQuantity = 0,
        Tags = ["mobile", "tech", "bestseller"]
    },
    new()
    {
        Id = 3, Name = "Headphones", Category = "Electronics", Price = 199.99m, StockQuantity = 60,
        Tags = ["audio", "wireless"]
    },
    new()
    {
        Id = 4, Name = "Monitor", Category = "Electronics", Price = 349.00m, StockQuantity = 25,
        Tags = ["display", "work", "tech"]
    },
    new()
    {
        Id = 5, Name = "Coffee Maker", Category = "Home Appliances", Price = 89.99m, StockQuantity = 30,
        Tags = ["kitchen", "coffee"]
    },
    new()
    {
        Id = 6, Name = "Vacuum Cleaner", Category = "Home Appliances", Price = 249.00m, StockQuantity = 12,
        Tags = ["cleaning", "home"]
    },
    new()
    {
        Id = 7, Name = "Refrigerator", Category = "Home Appliances", Price = 1549.00m, StockQuantity = 5,
        Tags = ["kitchen", "large", "home"]
    },
    new()
    {
        Id = 8, Name = "Office Chair", Category = "Furniture", Price = 179.90m, StockQuantity = 20,
        Tags = ["office", "ergonomic"]
    },
    new()
    {
        Id = 9, Name = "Desk", Category = "Furniture", Price = 299.00m, StockQuantity = 10,
        Tags = ["office", "work", "wood"]
    },
    new()
    {
        Id = 10, Name = "Bookshelf", Category = "Furniture", Price = 129.50m, StockQuantity = 18,
        Tags = ["storage", "wood"]
    },
    new()
    {
        Id = 11, Name = "Running Shoes", Category = "Clothing", Price = 119.99m, StockQuantity = 50,
        Tags = ["sport", "footwear", "bestseller"]
    },
    new()
    {
        Id = 12, Name = "Winter Jacket", Category = "Clothing", Price = 229.00m, StockQuantity = 22,
        Tags = ["winter", "outerwear"]
    },
    new()
    {
        Id = 13, Name = "T-Shirt", Category = "Clothing", Price = 19.99m, StockQuantity = 150,
        Tags = ["casual", "cotton", "basic"]
    },
    new()
    {
        Id = 14, Name = "Novel", Category = "Books", Price = 14.99m, StockQuantity = 80, Tags = ["fiction", "reading"]
    },
    new()
    {
        Id = 15, Name = "Cookbook", Category = "Books", Price = 34.50m, StockQuantity = 0,
        Tags = ["cooking", "recipes", "kitchen"]
    },
};

var discountedOnBlackFriday = products
    .Select(p => new
    {
        Title = $"{p.Name} - ${p.Price}, DROPPED PRICE!!!",
        DiscountedPrice = Math.Round(p.Price * 0.85m, 0)
    })
    .ToList();

var top3CheapestOnBlackFriday = discountedOnBlackFriday
    .OrderBy(p => p.DiscountedPrice)
    .Skip(3)
    .Take(3)
    .ToList();


var report = products
    .Select((p, i) => new ProductReport
    {
        Id = i + 1,
        Name = p.Name,
        Total = p.Price * p.StockQuantity
    })
    .ToList();

var first = report[0];
first.Name = "New Name";

// foreach (var r in report)
// {
//     Console.WriteLine($"{r.Id} {r.Name}: {r.Total}");   
// }

var prices = products
    .Select(p => p.Price)
    .ToList();

var nested = products // List<List<string>>
    .Select(p => p.Tags)
    .ToList();

var tags = products
    .SelectMany(p => p.Tags)
    .Distinct()
    .ToList();

// foreach (var list in nested)
// {
//     foreach (var tag in list)
//     {
//         Console.WriteLine(tag);
//     }
// }
//
// Console.WriteLine("----------------------------");
// foreach (var tag in tags)
// {
//     Console.WriteLine(tag);
// }

var mostExpensiveProducts = products
    .OrderBy(x => x.Id)
    .ToList();

// foreach (var product in mostExpensiveProducts)
// {
//     Console.WriteLine($"{product.Name} - ${product.Price} - ${product.Category}");
// }


var a = products
    .Where(p => p.StockQuantity > 0)
    .ToList();

var b = products
    .TakeWhile(p => p.StockQuantity > 0)
    .ToList();


foreach (var product in a)
{
    Console.WriteLine($"{product.Name} - ${product.Price} - ${product.Category}");
}

Console.WriteLine("----------------------------");

foreach (var product in b)
{
    Console.WriteLine($"{product.Name} - ${product.Price} - ${product.Category}");
}

var cheap = products
    .OrderBy(p => p.Price)
    .SkipWhile(p => p.Price < 1000m)
    .Count();

var cheapWhere = products
    .Where(p => p.Price > 1000m)
    .Count();

Console.WriteLine(cheap + "   " + cheapWhere);

var stockValue = products.Sum(p => p.StockQuantity * p.Price);

int inStock = products.Count(p => p.StockQuantity > 15);

Console.WriteLine(inStock);

var min = products.Min(p => p.Price);
var max = products.Max(p => p.Price);
var avg = products.Average(p => p.Price);

var maxProduct = products.MinBy(p => p.Price);

Console.WriteLine($"{maxProduct.Name} {maxProduct.Price} {maxProduct}");
