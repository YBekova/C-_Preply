using System.ComponentModel;
using C__Preply;

List<TestResult> results = new List<TestResult>();
results.Add(new TestResult(1, "PASS"));
results.Add(new TestResult(2, "PASS"));
results.Add(new TestResult(3, "FAIL"));
results.Add(new TestResult(4, "FAIL"));
results.Add(new TestResult(5, "FAIL"));
results.Add(new TestResult(6, "FAIL"));
results.Add(new TestResult(1, "FAIL"));
results.Add(new TestResult(6, "PASS"));

HashSet<int> uniqueIds = new HashSet<int>();
var duplicateCount = 0;

Dictionary<string, int> counts = new Dictionary<string, int>(); 

foreach (var result in results)
{
    if (!uniqueIds.Add(result.Id))
    {
        duplicateCount++;
        Console.WriteLine($"Repeating: id = {result.Id}");   
    }
    else
    {
        if (counts.TryGetValue(result.Status, out int count))
        {
            counts[result.Status] = count + 1;
        }
        else
        {
            counts[result.Status] = 1;
        }
        
    }
}

foreach (var pair in counts)
{
    Console.WriteLine($"{pair.Key} = {pair.Value}");
}

Console.WriteLine($"\nTotal records: {results.Count}");
Console.WriteLine($"Unique tests: {uniqueIds.Count}");
Console.WriteLine($"Duplicates: {duplicateCount}");




