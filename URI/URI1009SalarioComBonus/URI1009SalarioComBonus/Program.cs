using System.Numerics;
using System.Reflection;

namespace URI1009SalarioComBonus
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nome;
            double salario, vendas, total;

            nome = Console.ReadLine();
            salario = double.Parse(Console.ReadLine());
            vendas = double.Parse(Console.ReadLine());


            total = vendas * 0.15 + salario;

            Console.WriteLine("TOTAL = R$ " + total.ToString("F2"));
        }
    }
}
