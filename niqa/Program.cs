// See https://aka.ms/new-console-template for more information
using System;

namespace niqa
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 20;
            int b = 5;

            Console.WriteLine($"{a} + {b} = {Add(a, b)}");
            Console.WriteLine($"{a} - {b} = {Subtract(a, b)}");
            Console.WriteLine($"{a} * {b} = {Multiply(a, b)}");
            Console.WriteLine($"{a} / {b} = {Divide(a, b)}");

            Console.ReadKey();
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

        static double Divide(int a, int b)
        {
            return (double)a / b;
        }
    }
}
