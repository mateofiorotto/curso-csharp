List<int> numbers = new List<int>();

numbers.Add(5);
numbers.Add(2);

Console.WriteLine(numbers.Count); //propiedad que devuelve la cantidad de elementos en la lista

// Inicialización de una lista con valores
List<int> numbers2 = new List<int>()
{
    1, 2, 3, 4, 5
};

Console.WriteLine(numbers2.Count);

numbers2.Add(6);

Console.WriteLine(numbers2.Count);

numbers.Clear();

Console.WriteLine(numbers.Count);