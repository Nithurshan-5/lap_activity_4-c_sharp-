using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(Add(10, 5));
        Console.WriteLine(Subtract(10, 5));
        Console.WriteLine(Multiply(10, 5));
        Console.WriteLine(Divide(10, 5));
    }

    static int Add(int a, int b)
    {
        return a + b;
    }

    static int Subtract(int a, int b)
    {
        return a - b;
    }

    static int Multiply(int a, int b)
    {
        return a * b;
    }

    static double Divide(double a, double b)
    {
        return a / b;
    }
}