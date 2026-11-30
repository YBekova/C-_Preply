namespace C__Preply;

class TestCase : INamed
{
    public string Name { get; }
 
    public TestCase(string name)
    {
        Name = name;
    }
}
