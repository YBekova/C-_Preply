namespace C__Preply;

public class TestSuite : INamed
{
    public string Name { get; }
    
    public TestSuite(string name)
    {
        Name = name;
    }
}