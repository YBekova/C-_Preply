namespace C__Preply;

public class ReportPrinter
{
    public void PrintNames<T>(List<T> items)
        where T : INamed
    {
        foreach (T item in items)
        {
            Console.WriteLine(item.Name);
        }
    }
}