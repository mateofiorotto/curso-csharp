using System.Text.Json;

//Serialización de un objeto a JSON
Beer myBeer = new Beer { Name = "Pale Ale", Brand = "Sierra Nevada" };
string json = JsonSerializer.Serialize(myBeer);

//Deserialización de JSON a un objeto
Beer beer = JsonSerializer.Deserialize<Beer>(json);

Console.WriteLine(json);
Console.WriteLine(beer.Name);

public class Beer
{
    public string Name { get; set; }
    public string Brand { get; set; }
}