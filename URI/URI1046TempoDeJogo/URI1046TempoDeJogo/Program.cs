using System;

namespace _1046
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int A, B, duracao;

            string[] v = Console.ReadLine().Split(' ');
            A = int.Parse(v[0]);
            B = int.Parse(v[1]);

            if (B > A)
            {
                duracao = B - A;
                Console.WriteLine("O JOGO DUROU " + duracao + " HORA(S)");
            }
            else 
            {
                duracao = 24 - A + B;
                Console.WriteLine("O JOGO DUROU " + duracao + " HORA(S)");
            }
        }
    }
}
