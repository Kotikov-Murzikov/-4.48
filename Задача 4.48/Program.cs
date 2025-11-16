
Console.Write("Введите первое число: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число: ");
double b = Convert.ToDouble(Console.ReadLine());

double i;
i = a % b;
double r;
r = b % a;

if (i == 0)
{
    Console.WriteLine($"Второй делитель первого.");
}
else if (r == 0)
{
    Console.WriteLine($"Первый делитель второго.");
}
else if (r == 0 & i == 0)
{
    Console.WriteLine($"Оба делители.");
}
else
{
    Console.WriteLine($"Никто не делитель.");
}