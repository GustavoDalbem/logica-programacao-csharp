namespace _1011_Esfera
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double vol, pi;

            double raio = double.Parse(Console.ReadLine());
            
            pi = 3.14159;
            vol =  (4.0/3) * pi * Math.Pow(raio, 3);

            Console.WriteLine("VOLUME = " + vol.ToString("F3"));
        }
    }
}
