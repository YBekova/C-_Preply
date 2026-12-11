namespace C__Preply;

public class BugTracker
{
    private Dictionary<string, BugReport> bugReports = new (StringComparer.OrdinalIgnoreCase);

    private HashSet<string> admissibleSeverity = new(StringComparer.OrdinalIgnoreCase)
    {
        "Low",
        "Medium",
        "High"
    };

    public void AddBug(BugReport bug)
    {
        if (string.IsNullOrWhiteSpace(bug.Id))
        {
            throw new ArgumentException("Bug id is required!");
        }
    
        if (string.IsNullOrWhiteSpace(bug.Title))
        {
            throw new ArgumentException("Bug title is required!");
        }

        if (!admissibleSeverity.Contains(bug.Severity))
        {
            throw new ArgumentException("Invalid severity!");
        }

        if (!bugReports.TryAdd(bug.Id, bug))
        {
            throw new ArgumentException($"Bug with id {bug.Id} already exists!");
        }
    }

    public BugReport? FindBug(string id)
    {
        if (bugReports.TryGetValue(id, out var bug))
        {
            return bug;
        }
        
        return null;
    }

    public bool RemoveBug(string id) => bugReports.Remove(id);

    public List<BugReport> GetAllBugs() => bugReports.Values.ToList();

    public Dictionary<string, int> GetStatistics()
    {
        var statistics = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"Low", 0 },
            {"Medium", 0 },
            {"High", 0 }
        };

        foreach (var bug in bugReports.Values )
        {
            statistics[bug.Severity]++;
        }
        return statistics;
    }
}