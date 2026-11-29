using C__Preply;

List<TestCase> tests = new List<TestCase>();

TestCase test1 = new TestCase("System login");
TestCase test2 = new TestCase("System logout");

tests.Add(test1);
tests.Add(test2);

List<TestSuite> suites = new List<TestSuite>();

TestSuite suite1 = new TestSuite("Authorization");
TestSuite suite2 = new TestSuite("Profile");

suites.Add(suite1);
suites.Add(suite2);

ReportPrinter printer = new ReportPrinter();

printer.PrintNames(tests);
printer.PrintNames(suites);

List<TestCase> emptyList = new List<TestCase>();

printer.PrintNames(emptyList);

List<int> numbers = new List<int>();
numbers.Add(1);
numbers.Add(2);
numbers.Add(3);

printer.PrintNames(numbers);