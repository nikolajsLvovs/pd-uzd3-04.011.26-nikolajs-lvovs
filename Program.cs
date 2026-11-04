using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ievadi kateti a");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("ievadi kateti b");
            double b = double.Parse(Console.ReadLine());
            double c = Math.Sqrt (a*a+b * b);
            double S = a * b / 2;
            double P = a + b + c;
            Console.WriteLine("hipotenūza = " + c);
            Console.WriteLine("laukums = " + S);
            Console.WriteLine("perimetrs = " + P); 
        }
    }
}
