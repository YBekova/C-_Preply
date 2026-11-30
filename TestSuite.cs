namespace C__Preply;

class TestSuite : INamed
{
    public string Name { get; }
 
    public TestSuite(string name)
    {
        Name = name;
    }
}