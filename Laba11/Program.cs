Console.Write("введите фамилию солдата: ");
string surname = Console.ReadLine()!;
Console.Write("введите рост (м): ");
double height = double.Parse(Console.ReadLine()!);
Console.Write("введите вес (кг): ");
double weight = double.Parse(Console.ReadLine()!);

Soldier soldier = new Soldier(surname, height, weight);
Console.WriteLine(soldier);

Console.Write("введите фамилию солдата: ");
surname = Console.ReadLine()!;
Console.Write("введите рост (м): ");
height = double.Parse(Console.ReadLine()!);
Console.Write("введите вес (кг): ");
weight = double.Parse(Console.ReadLine()!);
Console.Write("введите образование (начальное, среднее, высшее): ");
string education = Console.ReadLine()!;

EducatedSoldier educatedSoldier = new EducatedSoldier(surname, height, weight, education);
Console.WriteLine(educatedSoldier);

class Soldier
{
    public string? Surname { get; set; }

    private double height;
    public double Height
    {
        get { return height; }
        set
        {
            if (value > 0) height = value;
        }
    }

    private double weight;
    public double Weight
    {
        get { return weight; }
        set
        {
            if (value > 0) weight = value;
        }
    }

    public Soldier(string surname, double _height, double _weight)
    {
        Surname = surname;
        Height = _height;
        Weight = _weight;
    }

    protected virtual double Effect()
    {
        return Height * Weight;
    }

    public override string? ToString()
    {
        return $"фамилия: {Surname}, рост: {Height} м, вес: {Weight} кг, качество: {Effect():F2}";
    }
}

class EducatedSoldier : Soldier
{
    public string? Education { get; set; }

    public EducatedSoldier(string surname, double _height, double _weight, string _education)
        : base(surname, _height, _weight)
    {
        Education = _education;
    }
    protected override double Effect()
    {
        string edu = Education?.Trim().ToLower() ?? "";

        if (edu == "высшее")
        {
            return 2 * base.Effect();
        }
        else if (edu == "начальное")
        {
            return 0.5 * base.Effect();
        }
        else
        {
            return base.Effect();
        }
    }
    public override string? ToString()
    {
        return $"фамилия: {Surname}, рост: {Height} м, вес: {Weight} кг, образование: {Education}, качество: {Effect():F2}";
    }
}
