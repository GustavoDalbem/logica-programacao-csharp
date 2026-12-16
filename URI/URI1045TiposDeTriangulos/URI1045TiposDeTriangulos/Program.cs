using System;

namespace _1045
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double A, B, C, aux;

            string[] v = Console.ReadLine().Split(' ');
            A = double.Parse(v[0]);
            B = double.Parse(v[1]);
            C = double.Parse(v[2]);

            if (B > A)
            {
                aux = A;
                A = B;
                B = aux;
            }
            if (C > A)
            {
                aux = A;
                A = C;
                C = aux;
            }

            if (A >= (B + C))
            {
                Console.WriteLine("NAO FORMA TRIANGULO");
            }
            else if ((A * A) == (B * B) + (C * C))
            {
                Console.WriteLine("TRIANGULO RETANGULO");
            }
            else if ((A * A) > (B * B) + (C * C))
            {
                Console.WriteLine("TRIANGULO OBTUSANGULO");
            }
            else if ((A * A) < (B * B) + (C * C))
            {
                Console.WriteLine("TRIANGULO ACUTANGULO");
            }
            
            if (A == B && A == C && A == C && B == A && B == C && C == A && C == B)
            {
                Console.WriteLine("TRIANGULO EQUILATERO");
            }
            else if ( A == B || A == C || B == C)
            {
                Console.WriteLine("TRIANGULO ISOSCELES");
            }
        }
    }
}
