Console.Write("введите продолжительность разговора (в минутах): ");
double m = double.Parse(Console.ReadLine()!);
Console.Write("введите стоимость одной минуты: ");
double p = double.Parse(Console.ReadLine()!);
Call call = new Call(m, p);
call.Print();

Console.Write("введите количество разговоров по телефону за сутки: ");
int c = int.Parse(Console.ReadLine()!);
DailyCall dailyCall = new DailyCall(m, p, c);
dailyCall.Print();
class Call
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
    public Call(double _m, double _p)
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
class DailyCall : Call
{
    private int count;
    public int Count
    {
        get { return count; }
        set { if (value > 0) count = value; }
    }
    public DailyCall(double _m, double _p, int _c) : base(_m, _p)
    {
        Count = _c;
    }
    private double DailyTotalCost()
    {
        return Minutes * Price * Count;
    }
    public new void Print()
    {
        Console.WriteLine($"общая стоимость {Count} разговоров за сутки: {DailyTotalCost()} руб.");
    }
}
