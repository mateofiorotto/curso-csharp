//herencia
Programmer programmer1 = new Programmer("Mateo", 21, "C#");
Console.WriteLine(programmer1.GetInfo());
Console.WriteLine(programmer1.GetData());

Medic medic1 = new Medic("Ana", 30, "Cardiologia");
Console.WriteLine(medic1.GetInfo());
Console.WriteLine(medic1.GetData());

/*
 * Clase Persona 
 */
class People
{
    private string _name;
    private int _age;

    public People(string name, int age)
    {
        _name = name;
        _age = age;
    }

    public string GetInfo()
    {
        return _name + " " + _age;
    }
}
/**
 * Clase Programador 
 */
class Programmer : People
{
    private string _language;
    public Programmer(string name, int age, string language) : base(name, age)
    {
        _language = language; // agrego el campo especifico de la clase Programador
    }

    public string GetData()
    {
        return GetInfo() + " " + _language; // retornamos el metodo GetInfo de la clase padre y el lenguaje
    }
}

class Medic : People
{
    private string _speciality;
    public Medic(string name, int age, string speciality) : base(name, age)
    {
        _speciality = speciality;
    }
    public string GetData()
    {
        return GetInfo() + " " + _speciality;
    }
}