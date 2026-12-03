using System;

using System.Numerics;

namespace URI1061TempoDeUmEvento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] fraseInicio = Console.ReadLine().Split(' ');
            string diaInicio = fraseInicio[0];
            int numeroInicio = int.Parse(fraseInicio[1]);

            string[] horarioInicio = Console.ReadLine().Split(':');
            int horaInicio = int.Parse(horarioInicio[0]);
            int minutoInicio = int.Parse(horarioInicio[1]);
            int segundoInicio = int.Parse(horarioInicio[2]);

            string[] fraseFinal = Console.ReadLine().Split(' ');
            string diaFinal = fraseFinal[0];
            int numeroFinal = int.Parse(fraseFinal[1]);

            string[] horarioFinal = Console.ReadLine().Split(':');
            int horaFinal = int.Parse(horarioFinal[0]);
            int minutoFinal = int.Parse(horarioFinal[1]);
            int segundoFinal = int.Parse(horarioFinal[2]);

            int minuto, hora, dia, resto, totalInicio, totalFinal, duracao, diaEvento, horaEvento, minutoEvento, segundoEvento;

            minuto = 60;
            hora = 3600;
            dia = 86400;

            numeroInicio = numeroInicio * 86400;
            horaInicio = horaInicio * 3600;
            minutoInicio = minutoInicio * 60;

            numeroFinal = numeroFinal * 86400;
            horaFinal = horaFinal * 3600;
            minutoFinal = minutoFinal * 60;


            totalInicio = numeroInicio + horaInicio + minutoInicio + segundoInicio;
            totalFinal = numeroFinal + horaFinal + minutoFinal + segundoFinal;
            duracao = totalFinal - totalInicio;

            diaEvento = duracao / dia;
            resto = duracao % dia;
            horaEvento = resto / hora;
            resto = resto % hora;
            minutoEvento = resto / minuto;
            resto = resto % minuto;


            Console.WriteLine(diaEvento + " dia(s)");
            Console.WriteLine(horaEvento + " hora(s)");
            Console.WriteLine(minutoEvento + " minuto(s)");
            Console.WriteLine(resto + " segundo(s)");

        }
    }
}
