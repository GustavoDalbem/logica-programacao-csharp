using System;

namespace URI1020IdadeEmDias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int ano, dias, mes, resto, EntradaDias;

            EntradaDias = int.Parse(Console.ReadLine());

            ano = EntradaDias / 365;
            Console.WriteLine(ano + " ano(s)");
            resto = EntradaDias % 365;

            mes =  resto / 30;
            Console.WriteLine(mes + " mes(es)");
            resto = resto % 30;

            dias = resto / 1;
            Console.WriteLine(dias + " dia(s)");

        }
    }
}
