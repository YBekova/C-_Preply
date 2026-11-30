namespace C__Preply;

class Box<T> : INamed
{
    public string Name { get; }

    public T Value { get; private set; }
 
    public Box(T value)
    {
        Value = value;
    }
    
    public void Replace(T value)
    {
        Value = value;
    }
    
    public void PrintName(INamed item){
        Console.WriteLine(item.Name);
    }
    
    public void PrintNames(List<INamed> items)
    {
        foreach (var item in items)
        {
            Console.WriteLine(item.Name);
        }
    }

}
