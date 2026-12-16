using System;

namespace _1041
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x, y;

            string[] v = Console.ReadLine().Split(' ');
            x = double.Parse(v[0]);
            y = double.Parse(v[1]);

            if (x == 0.0 && y == 0.0)
            {
                Console.WriteLine("Origem");
            }
            else if (x == 0.0)
            {
                Console.WriteLine("Eixo Y");
            }
            else if (y == 0.0)
            {
                Console.WriteLine("Eixo X");
            }
            else if (x > 0 && y > 0)
            {
                Console.WriteLine("Q1");
            }
            else if (x > 0 && y < 0)
            {
                Console.WriteLine("Q4");
            }
            else if (x < 0 && y < 0)
            {
                Console.WriteLine("Q3");
            }
            else
            {
                Console.WriteLine("Q2");
            }
        }
    }
}
