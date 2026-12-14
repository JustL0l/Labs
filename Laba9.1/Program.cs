Console.Write("введите продолжительность разговора (в минутах): ");
double m = double.Parse(Console.ReadLine()!);
Console.Write("введите стоимость одной минуты: ");
double p = double.Parse(Console.ReadLine()!);

Zvonok zvonok = new Zvonok(m, p);
zvonok.Print();

class Zvonok
{
    private double minutes;
    public double Minutes
    {
        get { return minutes; }
        set { if (value > 0) minutes = value; }
    }

    private double price;
    public double Price
    {
        get { return price; }
        set { if (value > 0) price = value; }
    }

    public Zvonok(double _m, double _p)
    {
        Minutes = _m;
        Price = _p;
    }

    private double TotalCost()
    {
        return minutes * price;
    }

    public void Print()
    {
        Console.WriteLine($"разговор длительностью {minutes} минут по цене {price} руб./мин. стоит {TotalCost()} руб.");
    }
}
