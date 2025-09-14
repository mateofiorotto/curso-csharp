Sale mySale = new Sale(1, 100, DateTime.Now);
mySale.Total = 500; //asignar valor a la propiedad Total
Console.WriteLine(mySale.Total);

class Sale
{
    private long _id;
    private int _total;
    private DateTime _date;

    //Accesors o getters
    public string Date
    {
        get
        {
            return _date.ToLongDateString();
        }

    }

    public int Total
    {
        get
        {
            return _total;
        }
        set
        {
            if (value < 0)
            {
                value = 0;
            }
            _total = value;

            //value es la palabra reservada que representa el valor que se le quiere asignar a la propiedad
        }
        //Tambien se podria hacer un _total.toString() para devolverlo como string si el metodo lo requiere
        //_total.ToString("#.00); --> formato de 2 decimales

    }


    public Sale(long id, int total, DateTime date)
    {
        this._id = id;
        this._total = total;
        this._date = date;
    }
}