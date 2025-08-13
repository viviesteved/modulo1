namespace exer6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota1 = 7.5;
            double nota2 = 8.0;
            double nota3 = 6.5;

            int frequencia = 75;

            double media = (nota1 + nota2 + nota3) / 3;

            bool mediaAprovado = media >= 7.0;
            bool frequenciaAprovada = frequencia >= 75;
            bool aprovado = mediaAprovado && frequenciaAprovada;

            Console.WriteLine($"nota 1 {nota1}");
            Console.WriteLine($"nota 2 {nota2}");
            Console.WriteLine($"nota 3 {nota3}");
            Console.WriteLine($"frequencia {frequencia}%");
            Console.WriteLine();
            Console.WriteLine($"media {media :F2}");
            Console.WriteLine($"aluno aprovado {aprovado}");



        }
    }
}
