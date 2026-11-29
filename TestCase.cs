namespace C__Preply;

public class TestCase : INamed
{
    public string Name { get; }

    public TestCase(string name)
    {
        Name = name;
    }
}