using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(TempConverter.CelsiusToFahrenheit(25));
        Console.WriteLine(TempConverter.FahrenheitToCelsius(77));
    }
}

public static class TempConverter
{
    public static double CelsiusToFahrenheit(double celsius)
    {
        return (celsius * 9 / 5) + 32;
    }

    public static double FahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 5 / 9;
    }
}
