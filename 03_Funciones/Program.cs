// Funciones

Show();

Sum(3,4);

Console.WriteLine(Welcome()); // o podemos definir string texto = Welcome() y mostrarlo con writeline

Console.WriteLine(Mul(2, 2)); // lo mismo que el anterior

//Funcion que no devuelve valor y no recibe parámetros
static void Show()
{
    Console.WriteLine("Hello from Function Show()");
}

//Funcion que no devuelve valor y recibe parámetros
static void Sum(int num1, int num2)
{
    int num3 = num1 + num2;

    Console.WriteLine(num3);
}

//Funcion que devuelve valor y no recibe parametros
static string Welcome()
{
    return "Hello User";
}

//Funcion que devuelve valor y recibe parametros
static int Mul(int num1, int num2)
{
    int num3 = num1 * num2;

    return num3;
}