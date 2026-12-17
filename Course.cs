namespace C__Preply;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Category { get; set; }
    public string Level { get; set; }
    public decimal Price { get; set; }
    public int DurationHours { get; set; }
    public int Rating { get; set; }
    public bool IsAvailable { get; set; }


    public Course(int id, string title, string category, string level, decimal price, int durationHours, int rating,
        bool isAvailable)
    {
        Id = id;
        Title = title;
        Category = category;
        Level = level;
        Price = price;
        DurationHours = durationHours;
        Rating = rating;
        IsAvailable = isAvailable;
    }

}