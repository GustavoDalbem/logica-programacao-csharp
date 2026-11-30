using System;
using System.Runtime.InteropServices;

namespace URI1013OMaior
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int  A, B, C, MaiorAB, Resultado;

            string[] ABS = Console.ReadLine().Split(' ');
            A = int.Parse(ABS[0]);
            B = int.Parse(ABS[1]);
            C = int.Parse(ABS[2]);

            MaiorAB = (A + B + Math.Abs(A - B)) / 2;
            Resultado = (MaiorAB + C + Math.Abs(MaiorAB - C)) / 2;

            Console.WriteLine(Resultado + " eh o maior");
        }
    }
}