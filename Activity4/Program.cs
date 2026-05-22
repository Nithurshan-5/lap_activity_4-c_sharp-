using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(ReverseString("hello"));
        Console.WriteLine(IsPalindrome("racecar"));
    }

    public static string ReverseString(string text)
    {
        string result = "";

        for (int i = text.Length - 1; i >= 0; i--)
        {
            result += text[i];
        }

        return result;
    }

    public static bool IsPalindrome(string text)
    {
        return text == ReverseString(text);
    }
}