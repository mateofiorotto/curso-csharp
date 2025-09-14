List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

foreach(int number in numbers)
{
    Console.WriteLine(number);
}

List<People> people = new List<People>
{
    new People { Name = "Alice", Age = 30 },
    new People { Name = "Bob", Age = 25 },
    new People { Name = "Charlie", Age = 35 }
};

Show(people);

people.RemoveAt(1); // borrar el elemento del indice 1 (segunda posicion)

Show(people);

static void Show(List<People> people)
{
    Console.WriteLine("--- People list:");
    foreach (People person in people)
    {
        Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
    }
}

public class People
{
    public string Name { get; set; }
    public int Age { get; set; }
}