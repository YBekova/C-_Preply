using C__Preply;

var testBox = new Box<TestCase>(new TestCase("Test"));
Console.WriteLine(testBox.Value.Name);

var testCase = new TestCase("Text");
var testSuite = new TestSuite("TestSuite");

// testBox.PrintName(testCase);
// testBox.PrintName(testSuite);
// testBox.PrintName(testBox);

var list = new List<Box<TestCase>>
{
    testBox,
    new(new TestCase("New Test V2"))
};

foreach (var box in list)
{
    Console.WriteLine(box.Value.Name);
}

var dict = new Dictionary<int, string>
{
    {1, "Test"},
    {2, "New Test"},
    {3, "Failed test"}
};

Console.WriteLine(dict[1]);