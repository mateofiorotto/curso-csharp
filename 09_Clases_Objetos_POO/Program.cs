// Clases y objetos

//crear objeto venta
Sale sale1 = new Sale(1, 100, DateTime.Now); //instanciar
sale1.Show();
Console.WriteLine(sale1.GetInfo());

Sale sale2 = new Sale(2, 3100, DateTime.Now);
sale2.Show();
Console.WriteLine(sale2.GetInfo());

// Crear clase/molde
class Sale
{
    //propiedades
    private long _id;
    private int _total;
    private DateTime _date;

    //Constructor para obligar a inicializar las propiedades, si no, mi objeto no existe
    public Sale(long id, int total, DateTime date)
    {
        this._id = id;
        this._total = total; //this = parametro, = total = propiedad de la clase
        this._date = date;
    }

    //metodos
    public string GetInfo()
    {
        return _id + " - " + _total + " - " + _date.ToLongDateString();
    }
    public void Show()
    {
        Console.WriteLine("Hello, I'm a Sale"); 
        //no es buena practica realmente devolver un writeline ya que cerramos la funcionalidad
    }
}
