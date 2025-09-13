//Ifs
bool hungry = true;
bool haveMoney = true;

if (hungry && haveMoney && restaurantOpen("Asado Argentino", 9)) // para condicionar con AND usamos &&, con OR ||
{
    Console.WriteLine("Buy food and eat");
} else
{
    Console.WriteLine("You can't eat");
}

static bool restaurantOpen(string restaurantName, int currentHour = 0)
{
    if(restaurantName == "Asado Argentino" && currentHour > 8 && currentHour < 23)
    {
        return true;
    }
    else if(restaurantName == "Restaurant 24/7")
    {
        return true;
    } else
    {
        return false;
    }

    
}