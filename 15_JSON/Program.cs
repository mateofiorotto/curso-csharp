Beer myBeer = new Beer { Name = "Pale Ale", Brand = "Sierra Nevada" };

string json = "{\"Name\": \"Pikantus\", \"Brand\": \"Erdinger\"}";

//representar coleccion de objetos
Beer[] beers = new Beer[]
{
    new Beer { Name = "Pale Ale", Brand = "Sierra Nevada" },
    new Beer { Name = "Pikantus", Brand = "Erdinger" }
};

string json2 = "[" +
    "{\"Name\": \"Pale Ale\", \"Brand\": \"Sierra Nevada\"}, " +
    "{\"Name\": \"Pikantus\", \"Brand\": \"Erdinger\"}" +
    "]";

//formato puro:
//{
//    "Name": "Pikantus",
//    "Brand": "Erdinger"
//}

public class Beer
{
    public string Name { get; set; }
    public string Brand { get; set; }
}