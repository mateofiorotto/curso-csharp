int i = 0;

while(i < 5)
{
    Console.WriteLine("Value of I: " + i);
    i++; // (i = i +1)sumamos +1 a i por cada vuelta, si no entra en un loop infinito
}

int j = 0;

while (j < 10)
{
    //rompemos el bucle cuando j es mayor que 5
    if (j > 5)
    {
        break;
    }

    Console.WriteLine("Value of J: " + j);
    j++;
}

//recorrido de arreglos (for es mejor)
string[] carsBrands = { "BMW", "Volvo", "Ford", "Mazda" };

int index = 0;

while (index < carsBrands.Length)
{
    Console.WriteLine(carsBrands[index]); //imprime cada marca de auto segun el indice
    index++;
}

//do while
bool run = false;
do //primero ejecuta el bloque y luego evalua la condicion
{
    Show();
} while (run); //como run es false, no vuelve a ejecutar el bloque

static void Show()
{
    Console.WriteLine("Entered once");
}