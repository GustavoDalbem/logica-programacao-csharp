using System;

namespace _1048
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double salario, novoSalario, reajuste, percentual;

            salario = double.Parse(Console.ReadLine());

            if (salario <= 400.00)
            {
                percentual = 15;
                reajuste = salario * percentual / 100;
                novoSalario = salario + reajuste;
            }
            else if (salario <= 800.00)
            {
                percentual = 12;
                reajuste = salario * percentual / 100;
                novoSalario = salario + reajuste;
            }
            else if (salario <= 1200.00)
            {
                percentual = 10;
                reajuste = salario * percentual / 100;
                novoSalario = salario + reajuste;
            }
            else if (salario <= 2000.00)
            {
                percentual = 7;
                reajuste = salario * percentual / 100;
                novoSalario = salario + reajuste;
            }
            else
            {
                percentual = 4;
                reajuste = salario * percentual / 100;
                novoSalario = salario + reajuste;
            }


            Console.WriteLine("Novo salario: " + novoSalario.ToString("F2"));
            Console.WriteLine("Reajuste ganho: " + reajuste.ToString("F2"));
            Console.WriteLine("Em percentual: " + percentual + " %");

        }
    }
}
