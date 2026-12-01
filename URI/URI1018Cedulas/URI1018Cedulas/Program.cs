using System;

namespace URI1018Cedulas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N, resto, CedulaCem, CedulaCinquenta, CedulaVinte, CedulaDez, CedulaCinco
                , CedulaDois, CedulaUm;
            
            N = int.Parse(Console.ReadLine());
           
            Console.WriteLine(N);

            CedulaCem = N / 100;
            Console.WriteLine(CedulaCem + " nota(s) de R$ 100,00");
            resto = N % 100;

            CedulaCinquenta = resto / 50;
            Console.WriteLine(CedulaCinquenta + " nota(s) de R$ 50,00");
            resto = resto % 50;

            CedulaVinte = resto / 20;
            Console.WriteLine(CedulaVinte + " nota(s) de R$ 20,00");
            resto = resto % 20;

            CedulaDez = resto / 10;
            Console.WriteLine(CedulaDez + " nota(s) de R$ 10,00");
            resto = resto % 10;

            CedulaCinco = resto / 5;
            Console.WriteLine(CedulaCinco + " nota(s) de R$ 5,00");
            resto = resto % 5;

            CedulaDois = resto / 2;
            Console.WriteLine(CedulaDois + " nota(s) de R$ 2,00");
            resto = resto % 2;

            CedulaUm = resto / 1;
            Console.WriteLine(CedulaUm + " nota(s) de R$ 1,00");
            resto = resto % 1;

        }
    }
}
