Math math = new Math();
Console.WriteLine(math.Sum(2, 3)); // llamando al método con enteros
Console.WriteLine(math.Sum("2", "3")); // llamando al método con cadenas

//tambien se puede escribir asi: int[] numbers = { 1, 2, 3, 4, 5 };
int[] numbers = new int[] { 1, 2, 3, 4, 5 };
Console.WriteLine(math.Sum(numbers));



public class Math
{
    public int Sum(int a, int b)
    {
        return a + b;
    }

    public int Sum(string a, string b)
    {
        //los convertimos a enteros
        return int.Parse(a) + int.Parse(b);
    }

    public int Sum(int[] numbers)
    {
        int result = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            result += numbers[i];
        }

        return result;
    }
}