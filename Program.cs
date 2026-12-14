using C__Preply;

var tests = new List<TestResult>
{
    new("Login", true, 0.8),
    new("WrongPassword", false, 1.2),
    new("Profile", true, 2.5),
    new("Search", false, 3.0),
    new("Logout", false, 2.0)
};

// var failed = new List<TestResult>();
//
// foreach (var test in tests)
// {
//     if (IsFailed(test))
//     {
//         failed.Add(test);
//     }
// }

var failedList = tests
    .Where(test => !test.IsPassed)
    .ToList();

var slowList = tests
    .Where(test => test.DurationSeconds > 2)
    .ToList();

// using previously filtered list
var failedSlowList = failedList
    .Where(test => test.DurationSeconds > 2)
    .ToList();

// using source list 1
var failedSlowList2 = tests
    .Where(test => !test.IsPassed && test.DurationSeconds > 2)
    .ToList();

// using source list 2, few where
var failedSlowList3 = tests
    .Where(test => !test.IsPassed)
    .Where(test => test.DurationSeconds >= 2)
    .ToList();

tests.RemoveAt(tests.Count - 1);

Console.WriteLine(failedSlowList3.Count);



// var countFailedSlowList = tests
//     .Any(test => !test.IsPassed && test.DurationSeconds > 2);
//  
// Console.WriteLine(countFailedSlowList);


bool IsFailed(TestResult test) => !test.IsPassed;

