People people1 = new People { Name = "Alice", Age = 30 };

People people2 = new People { Name = "Bob", Age = 25 };

people2.Name = "Charlie";
//Console.WriteLine(people2); --> esto no se puede ya que no pertenece a la clase por ser static
Console.WriteLine("Hola: " + people2.Name);

Console.WriteLine(People.GetCount());

public class People
{
    public static int Count { get; set; } = 0;
    public string Name { get; set; }
    public int Age { get; set; }

    public People()
    {
        Count++;
    }

    public static string GetCount()
    {
        //return "La clase se ha usado: " + Count + " veces";
        
        // INTERPOLACION:
        return $"La clase se ha usado: {Count} veces";
    }
}

public static class A
{
    //metodos estaticos si o si
    public static void Some()
    {
        Console.WriteLine("Hola");
    }
}




