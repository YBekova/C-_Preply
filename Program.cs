using C__Preply;

var emptyBugs = new List<Bug>();
var bugs = new List<Bug>
{
    new Bug { Id = 1, Title = "Кнопка входа не реагирует",
        Module = "Login", Severity = 1, IsOpen = true, HoursToFix = 4.0 },
    new Bug { Id = 2, Title = "Опечатка в заголовке профиля",
        Module = "Profile", Severity = 4, IsOpen = true, HoursToFix = 0.5 },
    new Bug { Id = 3, Title = "Неверная сумма в корзине",
        Module = "Cart", Severity = 1, IsOpen = false, HoursToFix = 6.0 },
    new Bug { Id = 4, Title = "Поиск не находит по части слова",
        Module = "Search", Severity = 2, IsOpen = true, HoursToFix = 3.0 },
    new Bug { Id = 5, Title = "Аватар не загружается",
        Module = "Profile", Severity = 3, IsOpen = true, HoursToFix = 2.0 },
    new Bug { Id = 6, Title = "Скидка применяется дважды",
        Module = "Cart", Severity = 2, IsOpen = true, HoursToFix = 5.0 },
    new Bug { Id = 7, Title = "Пароль виден в логах",
        Module = "Login", Severity = 1, IsOpen = true, HoursToFix = 2.0 },
    new Bug { Id = 8, Title = "Фильтр сбрасывается послеобновления", Module = "Search", Severity = 3, IsOpen = false,
        HoursToFix = 1.5 },
    new Bug { Id = 9, Title = "Корзина долго загружается",
        Module = "Cart", Severity = 3, IsOpen = true, HoursToFix = 8.0 },
    new Bug { Id = 10, Title = "Нет сообщения об ошибке входа",
        Module = "Login", Severity = 4, IsOpen = false, HoursToFix = 1.0 },
    
};

//Task 1
var responseTimes = new List<int> { 120, 450, 300, 0, 980, 450, 75 };

var longResponse = responseTimes
    .Where(x => x > 300)
    .ToList();
foreach (var response in longResponse)
{
    Console.WriteLine(response);
}

//Task 2

var countResponse1 = responseTimes
    .Count(x => x > 300);
Console.WriteLine(countResponse1);

var countResponse2 = responseTimes
    .Count(x => x >= 300);
Console.WriteLine(countResponse2);

//Task 3

var moreThan = responseTimes
    .Any(x => x > 1000);
Console.WriteLine(moreThan);

var zero = responseTimes
    .Any(x => x == 0);
Console.WriteLine(zero);
    
//Task 4

var ascending = responseTimes
    .OrderBy(x => x)
    .ToList();
foreach (var response in ascending)
{
    Console.WriteLine(response);
}

var descending = responseTimes
    .OrderByDescending(x => x)
    .ToList();
foreach (var response in descending)
{
    Console.WriteLine(response);
}

int a = responseTimes.FirstOrDefault(t => t > 1000);
int b = responseTimes.FirstOrDefault(t => t < 100);
Console.WriteLine(a);
Console.WriteLine(b);

//Task 5

var seconds = responseTimes
    .Select(x => x / 1000.0)
    .ToList();
foreach (var response in seconds)
{
    Console.WriteLine(response);
}

// Task 6

Console.WriteLine("List of open bugs: ");

var openBugs = emptyBugs
    .Where(x => x.IsOpen)
    .ToList();

foreach (var bug in openBugs)
{
    Console.WriteLine($"{bug.Id} - {bug.Title}");
}

var openBugsCount = emptyBugs.Count(x => x.IsOpen);
Console.WriteLine(openBugsCount);

//Task 7
var criticalBugs = new List<Bug>();
foreach (var bug in bugs)
{
    if(bug.IsOpen && bug.Severity == 1)
    {
        criticalBugs.Add(bug);
    }
}
foreach (var bug in criticalBugs)
{
    Console.WriteLine($"{bug.Id} - {bug.Title}");
}

var criticalBugsLinq = bugs
    .Where(x => x.IsOpen && x.Severity == 1)
    .ToList();
foreach (var bug in criticalBugsLinq)
{
    Console.WriteLine($"{bug.Id} - {bug.Title}");
}

//Task 8
var hasOpenSearch = emptyBugs.Any(x => x.IsOpen && x.Module == "Search");
Console.WriteLine(hasOpenSearch);

var hasOpenPayment = emptyBugs.Any(x => x.IsOpen && x.Module == "Payment");
Console.WriteLine(hasOpenPayment);

var hasClosedCritical = bugs.Any(x => !x.IsOpen && x.Severity == 1);
Console.WriteLine(hasClosedCritical);

//Task 9
var countMoreThanTwo = bugs.Count(x => x.HoursToFix > 2);
Console.WriteLine(countMoreThanTwo);

var countTwoOrMore = bugs.Count(x => x.HoursToFix >= 2);
Console.WriteLine(countTwoOrMore);

//Task 10 
var filteredBugs = bugs 
    .Where(x => x.IsOpen 
     && (x.Module == "Cart" || x.Module == "Login") &&
     x.Severity <= 2);

foreach (var bug in filteredBugs)
{
    Console.WriteLine($"{bug.Id} - {bug.Title}");
}
