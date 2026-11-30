var results = new Dictionary<string, string>();

results.Add("TC-01", "PASS");
results.Add("TC-02", "FAIL");
results["TC-02"] = "PASS";
results["TC-03"] = "FAIL";
results["TC-04"] = "FAIL";
results["TC-05"] = "FAIL";


// var tryGet = results.GetValueOrDefault("TC-99", "NULL");
//
// Console.WriteLine(tryGet);

var counts = new Dictionary<string, int>();
 
foreach (var status in results.Values.ToList())
{
    if (counts.TryGetValue(status, out int count))
    {
        counts[status] = count + 1;
    }
    else
    {
        counts[status] = 1;
    }
}

foreach (var status in counts)
{
    Console.WriteLine($"{status.Key}: {status.Value}");
}
