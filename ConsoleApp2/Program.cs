using System;

class Program
{
    static void Main()
    { 
        RunTask3();
    }

    // ---------------- Task 1 ----------------
    static void RunTask1()
    {
        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        double sum = num1 + num2;

        Console.WriteLine("The sum is: " + sum);
    }

    // ---------------- Task 2 ----------------
    static void RunTask2()
    {
        double[] numbers = new double[5];

        Console.WriteLine("Enter 5 numbers:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Number {i + 1}: ");
            numbers[i] = Convert.ToDouble(Console.ReadLine());
        }

        double largest = numbers[0];
        for (int i = 1; i < 5; i++)
        {
            if (numbers[i] > largest)
                largest = numbers[i];
        }

        Console.WriteLine("The largest number is: " + largest);
    }

    // ---------------- Task 3 ----------------
    static void RunTask3()
    {
        string[] names = new string[3];
        double[] grades = new double[3];

        Console.WriteLine("Enter names and grades of 3 students:");

        for (int i = 0; i < 3; i++)
        {
            Console.Write($"Student {i + 1} name: ");
            names[i] = Console.ReadLine();

            Console.Write($"Student {i + 1} grade: ");
            grades[i] = Convert.ToDouble(Console.ReadLine());
        }

        double total = 0;
        for (int i = 0; i < 3; i++)
        {
            total += grades[i];
        }

        double average = total / 3;
        Console.WriteLine($"\nAverage grade: {average}");

        Console.WriteLine("\nStudents with grades above average:");
        for (int i = 0; i < 3; i++)
        {
            if (grades[i] > average)
            {
                Console.WriteLine($"{names[i]} ({grades[i]})");
            }
        }
    }
}
