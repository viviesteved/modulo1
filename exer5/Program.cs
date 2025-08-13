namespace exer5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int idadeParticipante = 17;
            bool temAutorização = true;
            bool jaJogou = false;

            Console.WriteLine($"idade: {idadeParticipante}");
            Console.WriteLine($"autorização: {temAutorização}");
            Console.WriteLine($"já jogou: {jaJogou}");

            bool maiorOuIgual16 = idadeParticipante >= 16;
            bool exatamente17 = idadeParticipante == 17;

            Console.WriteLine();
            Console.WriteLine($"maior ou igual a 16 anos: {maiorOuIgual16}");
            Console.WriteLine($"exatamente 17: {exatamente17}");
            bool podeJogar = maiorOuIgual16 && temAutorização;
            bool podeJogar1 = exatamente17 || jaJogou;
            bool podeJogar2 = !temAutorização;
            Console.WriteLine();
            Console.WriteLine($"pode jogar se (idade >= 16 e autorizção)? : {podeJogar}");
            Console.WriteLine($"pode jogar 1 se (idade == 17 ou já jogou antes)? : {podeJogar1}");
            Console.WriteLine($"pode jogar se (sem autorização)? : {podeJogar2}");
        }
    }
}
