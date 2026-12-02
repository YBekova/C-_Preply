namespace C__Preply;

public class TestResult
{
    public int Id { get; set; }
    public string Status { get; set; }

    public TestResult(int id, string status)
    {
        Id = id;
        Status = status;
    }
}