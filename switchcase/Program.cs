using System.Collections.Concurrent;

namespace switchcase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("avaliação de notas (A, B, C, D, E, F");

            char nota = 'B';

            Console.WriteLine($"Nota: {nota} ");
            switch (nota)
            {
                case 'A':
                    Console.WriteLine("parabens excelente desempenho");
                    break;
                case 'B':
                    Console.WriteLine("muito bom continue assim");
                        break;
                case 'C':
                    Console.WriteLine("melhore");
                    break;
                case 'D':
                    Console.WriteLine("melhore mais");
                    break;
                case 'E':
                    Console.WriteLine("ruim");
                    break;
                case 'F':
                    Console.WriteLine("reprovado, péssimo");
                    break;
            }

        }
    }
}
