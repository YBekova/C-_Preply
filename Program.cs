using C__Preply;

var courses = new List<Course>()
{
    new Course(1, "C# Basics", "Programming", "Beginner", 5000m, 20, 4, true),
    new Course(2, "Python Basics", "Programming", "Beginner", 5000m, 25, 5, true),
    new Course(3, "Advanced C#", "Programming", "Advanced", 15000m, 60, 5, true),
    new Course(4, "UI/UX Design", "Design", "Beginner", 7000m, 30, 4, true),
    new Course(5, "Figma Basics", "Design", "Beginner", 4000m, 15, 5, true),
    new Course(6, "Graphic Design", "Design", "Intermediate", 9000m, 40, 3, false),
    new Course(7, "Manual Testing", "Testing", "Beginner", 6000m, 25, 5, true),
    new Course(8, "Automation Testing", "Testing", "Advanced", 12000m, 50, 5, true),
    new Course(9, "API Testing", "Testing", "Intermediate", 8000m, 30, 5, true),
    new Course(10, "Java Basics", "Programming", "Beginner", 3000m, 20, 4, false)
};

void ShowAllCourses(List<Course> courses)
{
    if (!courses.Any())
    {
        Console.WriteLine("There's no courses in school right now!");
        return;
    }

    foreach (var course in courses)
    {
        Console.WriteLine($"Title: {course.Title}, " +
                          $"Category: {course.Category}, " +
                          $"Level: {course.Level}, " +
                          $"Price: {course.Price}, " +
                          $"Duration hours: {course.DurationHours}, " +
                          $"Rating: {course.Rating}, "  +
                          $"Avalability: {course.IsAvailable}");
    }
}

Console.WriteLine("Available courses for beginners:");

List<Course> beginnerCourseAvailable = courses
    .Where(x => x.Level == "Beginner" && x.IsAvailable)
    .OrderBy(x => x.Price)
    .ToList();

ShowAllCourses(beginnerCourseAvailable);

Console.Write("Enter course category: ");
var category = Console.ReadLine() ?? "";

if (!courses.Any(x => x.Category.Equals(category, StringComparison.OrdinalIgnoreCase)))
{
    Console.WriteLine("Invalid category!");
}
else
{
    List<Course> sortedByRating = courses
        .Where(x => x.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(x => x.Rating)
        .ThenBy(x => x.Price)
        .ToList();

    ShowAllCourses(sortedByRating);
}

Console.Write("Enter your budget for the course: ");
if (!decimal.TryParse(Console.ReadLine(), out var budget) || budget < 0)
{
    Console.WriteLine("Invalid budget!");
    
}
else
{
    Console.Write("Enter maximum duration in hours: ");

    if (!int.TryParse(Console.ReadLine(), out var maxDuration) || maxDuration <= 0)
    {
        Console.WriteLine("Invalid duration!");
    }
    else
    {
        List<Course> sortByBudget = courses
            .Where(x => x.Price <= budget &&
                        x.DurationHours <= maxDuration &&
                        x.IsAvailable)
            .ToList();

        ShowAllCourses(sortByBudget);
    }
}

Console.Write("Find course by ID: ");
if (!int.TryParse(Console.ReadLine(), out var id))
{
    Console.WriteLine("Invalid ID!");
}
else
{
    Course? found = courses
        .FirstOrDefault(x => x.Id == id);

    if (found is null)
    {
        Console.WriteLine("Course not found!");
    }
    else
    {
        ShowAllCourses(new List<Course> {found});
    }
}

Console.Write("Show cheapest course, enter category (Programming, Design, Testing): ");
var selectedCategory = Console.ReadLine() ?? "";

if (!courses.Any(x => x.Category.Equals(
        selectedCategory, StringComparison.OrdinalIgnoreCase)))
{
    Console.WriteLine("Invalid category!");
}
else
{
    Course? cheapestCourse = courses
        .Where(x => x.Category.Equals(selectedCategory,
                        StringComparison.OrdinalIgnoreCase)
                    && x.IsAvailable)
        .OrderBy(x => x.Price)
        .ThenByDescending(x => x.Rating)
        .FirstOrDefault();

    if (cheapestCourse is null)
    {
        Console.WriteLine("Course not found!");
    }
    else
    {
        ShowAllCourses(new List<Course> { cheapestCourse });
    }
}



