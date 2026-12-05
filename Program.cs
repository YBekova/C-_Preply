using C__Preply;
var tracker = new BugTracker();

while (true)
{
    Console.WriteLine("1. Add bug");
    Console.WriteLine("2. Find bug by ID");
    Console.WriteLine("3. Remove bug");
    Console.WriteLine("4. Show all bugs");
    Console.WriteLine("5. Show statistics");
    Console.WriteLine("0. Exit");
    
    Console.Write("Choose on option: ");
    string choice = Console.ReadLine();

    try
    {

        switch (choice)
        {
            case "1":
                Console.Write("Enter the bug id: ");
                string id = Console.ReadLine() ?? "";
                
                Console.Write("Enter the bug title: ");
                string title = Console.ReadLine() ?? "";
                
                Console.Write("Enter the bug severity: ");
                string severity = Console.ReadLine() ?? "";
                
                BugReport bugReport = new BugReport(id, title, severity);
                tracker.AddBug(bugReport);
                Console.WriteLine("\nBug added successfully");
                break;

            case "2":
                Console.Write("Enter the bug id: ");
                string bugId = Console.ReadLine() ?? "";
                
                BugReport? foundBug = tracker.FindBug(bugId);

                if (foundBug == null)
                {
                    Console.WriteLine("\nBug not found\n");
                }
                else
                {
                    Console.WriteLine($"Bug ID: {foundBug.Id}, Bug Title: {foundBug.Title}, Severity: {foundBug.Severity}");
                }
                break;

            case "3":
                Console.Write("Enter the bug id: ");
                string removeId = Console.ReadLine() ?? "";
                bool removed = tracker.RemoveBug(removeId);

                if (removed == true)
                {
                    Console.WriteLine("Bug removed successfully");
                }
                else
                {
                    Console.WriteLine("Bug not found");
                }
                break;

            case "4":
                ICollection<BugReport> allBugs = tracker.GetAllBugs();
                if (allBugs.Count == 0)
                {
                    Console.WriteLine("\nNo bugs found\n");
                }
                else
                {
                    foreach (BugReport bug in allBugs)
                    {
                        Console.WriteLine($"Bug ID: {bug.Id}, Title: {bug.Title}, Severity: {bug.Severity}");
                    }
                }
                break;

            case "5":
                Dictionary<string, int> statistics = tracker.GetStatistics();

                foreach (var kvp in statistics)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
                break;

            case "0":
                break;

            default:
                Console.WriteLine("Invalid choice");
                break;

        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}