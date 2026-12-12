using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть суму вкладу: ");
        double initialAmount = double.Parse(Console.ReadLine());

        Console.Write("Введіть річну ставку (%): ");
        double rate = double.Parse(Console.ReadLine());

        Console.Write("Введіть кількість років: ");
        int years = int.Parse(Console.ReadLine());

        double currentAmount = initialAmount;
        int doubleYear = -1;

        Console.WriteLine("\nРік | Початок року | Відсотки | Кінець року");
        Console.WriteLine("-------------------------------------------");

        for (int year = 1; year <= years; year++)
        {
            double startAmount = currentAmount;
            double interest = startAmount * (rate / 100);
            currentAmount = startAmount + interest;

            if (doubleYear == -1 && currentAmount >= initialAmount * 2)
            {
                doubleYear = year;
            }

            Console.WriteLine($"{year,3} | {startAmount,12:F2} | {interest,8:F2} | {currentAmount,11:F2}");
        }

        if (doubleYear != -1)
        {
            Console.WriteLine($"\nВклад подвоївся на {doubleYear}-й рік.");
        }
        else
        {
            Console.WriteLine("\nЗа вказаний термін вклад не подвоївся.");
        }

        Console.Write("\nВведіть розмір квадрата n (3-20): ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine();
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i == j || i + j == n - 1)
                {
                    Console.Write("#");
                }
                else if (i == 0 || i == n - 1 || j == 0 || j == n - 1)
                {
                    Console.Write("*");
                }
                else
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }
    }
}