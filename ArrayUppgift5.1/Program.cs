using System;

namespace Array;

public static class Program
{
    public static void Main(string[] args)
    {
        string[] meningar = {"Mening 1", "Andra Mening", "Sista mening" };

        foreach (string men in meningar)
        {
            Console.WriteLine(men);
            Console.WriteLine();
        }
    }
}
