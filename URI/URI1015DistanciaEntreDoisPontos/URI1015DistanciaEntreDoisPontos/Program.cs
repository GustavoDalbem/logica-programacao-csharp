using System;

namespace URI1015DistanciaEntreDoisPontos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x1, x2, y1, y2, CalculoDistancia1, CalculoDistancia2, CalculoDistancia3, CalculoDistancia4, CalculoDistancia5, CalculoDistancia6;

            string[] distancia1 = Console.ReadLine().Split(' ');
                x1 = double.Parse(distancia1[0]);
                y1 = double.Parse(distancia1[1]);

            string[] distancia2 = Console.ReadLine().Split(' ');
                x2 = double.Parse(distancia2[0]);
                y2 = double.Parse(distancia2[1]);

            CalculoDistancia1 = x2 - x1;
            CalculoDistancia2 = y2 - y1;
            CalculoDistancia3 = Math.Pow(CalculoDistancia1, 2);
            CalculoDistancia4 = Math.Pow(CalculoDistancia2, 2);
            CalculoDistancia5 = CalculoDistancia3 + CalculoDistancia4;
            CalculoDistancia6 = Math.Sqrt(CalculoDistancia5);

            Console.WriteLine(CalculoDistancia6.ToString("F4"));
        }
    }
}
