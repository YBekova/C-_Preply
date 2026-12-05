namespace C__Preply;

public class BugReport
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Severity { get; set; }
    
    public BugReport (string id, string title, string severity)
    {
        Id = id;
        Title = title;
        Severity = severity;
    }
    
}