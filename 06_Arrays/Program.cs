string[] friends = new string[7]
{
    "Mateo",
    "Franco",
    "Lucas",
    "Tuna",
    "Luque",
    "Samuel",
    null // no tiene valor
}; // solo guarda 7 strings

friends[6] = "Carlos"; // primera posicion = 0, definiendo la posicion que esta null

Console.WriteLine(friends[0]);
Console.WriteLine(friends[1]);
Console.WriteLine(friends[2]);
Console.WriteLine(friends[3]);
Console.WriteLine(friends[4]);
Console.WriteLine(friends[5]);
Console.WriteLine(friends[6]);
