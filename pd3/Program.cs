using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ievadi katetes a un b
            Console.WriteLine("ievadi kateti a:");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ievadi kateti b:");
            double b = Convert.ToDouble(Console.ReadLine());

            // Aprēķini pēc formulām
            double c = Math.Sqrt(a * a + b * b);
            double S = (a * b) / 2.0;
            double P = a + b + c;
            Console.WriteLine("Hipotenūza c = " + c);
            Console.WriteLine("Laukums S = " + S);
            Console.WriteLine("Perimetrs P =" + P);


        }
    }
}