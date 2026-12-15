using System;

namespace _1040
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float n1, n2, n3, n4, soma, mediaPonderada, exame, mediaFinal;

            string[] v = Console.ReadLine().Split(' ');
            n1 = float.Parse(v[0]);
            n2 = float.Parse(v[1]);
            n3 = float.Parse(v[2]);
            n4 = float.Parse(v[3]);

            n1 = n1 * 2;
            n2 = n2 * 3;
            n3 = n3 * 4;
            n4 = n4 * 1;

            soma = n1 + n2 + n3 + n4;
            mediaPonderada = soma / 10;
            Console.WriteLine("Media: " + Math.Round(mediaPonderada, 1).ToString("F1"));

            if (mediaPonderada >= 7.0)
            {
                Console.WriteLine("Aluno aprovado.");
            }
            else if (mediaPonderada < 5.0)
            {
                Console.WriteLine("Aluno reprovado.");
            }
            else
            {
                Console.WriteLine("Aluno em exame.");
                exame = float.Parse(Console.ReadLine());
                Console.WriteLine("Nota do exame: " + exame.ToString("F1"));
                mediaFinal = (mediaPonderada + exame) / 2;

                if (mediaFinal >= 5.0)
                {
                    Console.WriteLine("Aluno aprovado.");
                }
                else
                {
                    Console.WriteLine("Aluno reprovado.");
                }

                Console.WriteLine("Media final: " + mediaFinal.ToString("F1"));

            }

        }
    }
}
