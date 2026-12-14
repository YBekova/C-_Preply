namespace C__Preply;

class TestResult
{
    public string Name { get; }
    public bool IsPassed { get; }
    public double DurationSeconds { get; }
 
    public TestResult(string name,
        bool isPassed,
        double durationSeconds)
    {
        Name = name;
        IsPassed = isPassed;
        DurationSeconds = durationSeconds;
    }
}
