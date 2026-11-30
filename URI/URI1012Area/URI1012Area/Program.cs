using System;

namespace URI1012Area
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double A, B, C, Pi;

            string[] EntradaValores = Console.ReadLine().Split(' ');
            A = double.Parse(EntradaValores[0]);
            B = double.Parse(EntradaValores[1]);
            C = double.Parse(EntradaValores[2]);
            Pi = 3.14159;


            double AreaTriangulo = (A * C) / 2;
            double AreaCirculo = (Pi * Math.Pow(C, 2.0));
            double AreaTrapezio = ((A + B) * C) / 2;
            double AreaQuadrado = Math.Pow(B, 2.0);
            double AreaRetangulo = A * B;
            
            Console.WriteLine("TRIANGULO: " + AreaTriangulo.ToString("F3"));
            Console.WriteLine("CIRCULO: " + AreaCirculo.ToString("F3"));
            Console.WriteLine("TRAPEZIO: " + AreaTrapezio.ToString("F3"));
            Console.WriteLine("QUADRADO: " + AreaQuadrado.ToString("F3"));
            Console.WriteLine("RETANGULO: " + AreaRetangulo.ToString("F3"));
        }
    }
}
