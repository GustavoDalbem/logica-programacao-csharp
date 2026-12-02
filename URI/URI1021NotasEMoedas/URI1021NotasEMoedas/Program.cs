using System;

namespace URI1021NotasEMoedas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double N, resto;

            N = double.Parse(Console.ReadLine());
            Console.WriteLine("NOTAS:");


            int Cedula100 = (int) N / 100;
            Console.WriteLine(Cedula100 + " nota(s) de R$ 100.00");
            resto = N % 100;

            int Cedula50 = (int) resto / 50;
            Console.WriteLine(Cedula50 + " nota(s) de R$ 50.00");
            resto = resto % 50;

            int Cedula20 = (int) resto / 20;
            Console.WriteLine(Cedula20 + " nota(s) de R$ 20.00");
            resto = resto % 20;

            int Cedula10 = (int) resto / 10;
            Console.WriteLine(Cedula10 + " nota(s) de R$ 10.00");
            resto = resto % 10;

            int Cedula5 = (int) resto / 5;
            Console.WriteLine(Cedula5 + " nota(s) de R$ 5.00");
            resto = resto % 5;

            int Cedula2 = (int)resto / 2;
            Console.WriteLine(Cedula2 + " nota(s) de R$ 2.00");
            resto = resto % 2;

            Console.WriteLine("MOEDAS:");

            int Moeda1 = (int) resto / 1;
            Console.WriteLine(Moeda1 + " moeda(s) de R$ 1.00");
            resto = resto % 1;

            int Moeda050 = (int) (resto / 0.50);
            Console.WriteLine(Moeda050 + " moeda(s) de R$ 0.50");
            resto = resto % 0.50;

            int Moeda025 = (int)(resto / 0.25);
            Console.WriteLine(Moeda025 + " moeda(s) de R$ 0.25");
            resto = resto % 0.25;

            int Moeda010 = (int)(resto / 0.10);
            Console.WriteLine(Moeda010 + " moeda(s) de R$ 0.10");
            resto = resto % 0.10;

            int Moeda005 = (int)(resto / 0.05);
            Console.WriteLine(Moeda005 + " moeda(s) de R$ 0.05");
            resto = resto % 0.05;

            int Moeda001 = (int)((resto / 0.01) + 0.001);
            Console.WriteLine(Moeda001 + " moeda(s) de R$ 0.01");


        }
    }
}
