using System;

namespace Exercicio_Resolvido
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x, y, z;

            String[] vet = Console.ReadLine().Split(' ');

            x = int.Parse(vet[0]);
            y = int.Parse(vet[1]);
            z = int.Parse(vet[2]);

            if (x < y && y < z)
            {
                Console.WriteLine("MENOR = " + x);
            }
            else if (y < z)
            {
                Console.Write("MENOR = " + y);
            }
            else
            {
                Console.WriteLine("MENOR = " + z);
            }

        }
    }
}
