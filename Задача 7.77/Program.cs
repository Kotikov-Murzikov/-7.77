
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Введите n: ");
        //int n = int.Parse(Console.ReadLine());

        int h1 = 0, h2 = 0;
        int f1 = 0, f2 = 0;

        while (true)
        {
            int a = int.Parse(Console.ReadLine());
            if (a == 0) break;

            int b = int.Parse(Console.ReadLine());



            if (a == 1)
            {
                h1++;
                f1 += b;
            }
            else
            {
                h2++;
                f2 += b;
            }
        }
        
            Console.WriteLine($"1: {h1}, {f1} min");
        
            Console.WriteLine($"2: {h2}, {f2} min");
    }
}