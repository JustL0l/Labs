//12 уровень высокий уровень

Console.Write("введите размер массива: ");
int n = int.Parse(Console.ReadLine());
int[] mas = new int[n];
Console.WriteLine("введите числа: ");
for (int i = 0; i < mas.Length; i++)
{
    mas[i] = int.Parse(Console.ReadLine());
}
int k = 0;
for (int i = 0; i < mas.Length - 1; i++)
{
    for (int j = i + 1; j < mas.Length; j++)
    {
        if (mas[i] == mas[j])
        {
            Console.WriteLine($"одинаковые элементы: {i + 1}-й и {j + 1}-й");
            k++;
        }
    }
}
if (k == 0)
{
    Console.WriteLine("нет одинаковых элементов");
}
