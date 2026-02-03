

using System;
using System.Globalization;

class Program
{
    public static int Add(params int[] listNumbers)
    {
        int total = 0;

        foreach(int i in listNumbers) {
            total += i;
        }
        return total;
    }
    static void Main(string[] args)
    {
        int y=Add(1,2,3,4,5,6);
        Console.WriteLine(y);
    }
}

