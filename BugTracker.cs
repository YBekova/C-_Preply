namespace C__Preply;

public class BugTracker
{
    private Dictionary<string, BugReport>  bugReports = new Dictionary<string, BugReport>(StringComparer.OrdinalIgnoreCase);

    private HashSet<string> admissibleSeverity = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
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

        if (bugReports.ContainsKey(bug.Id))
        {
            throw new ArgumentException($"Bug with id {bug.Id} already exists!");
        }
        
        bugReports.Add(bug.Id, bug);
        
    }

    public BugReport? FindBug(string id)
    {
        if (bugReports.TryGetValue(id, out BugReport? bug))
        {
            return bug;
        }
        
        return null;
        
    }

    public bool RemoveBug(string id)
    {
        return bugReports.Remove(id);
    }

    public ICollection<BugReport> GetAllBugs()
    {
        return bugReports.Values;
    }

    public Dictionary<string, int> GetStatistics()
    {
        Dictionary<string, int> statistics = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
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