using System;

namespace _1035
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int A, B, C, D, soma;

            string[] vet = Console.ReadLine().Split(' ');
            A = int.Parse(vet[0]);
            B = int.Parse(vet[1]);
            C = int.Parse(vet[2]);
            D = int.Parse(vet[3]);


            if (A % 2 == 0 && B > C && D > A && (C + D) > (A + B) && C > 0 && D > 0)
            {
                Console.WriteLine("Valores aceitos");
            }
            else
            {
                Console.WriteLine("Valores nao aceitos");
            }
        }
    }
}
