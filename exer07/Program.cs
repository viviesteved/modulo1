namespace exer07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string senhaCorreta = "aulaCsharp";
            string senhaDigitada = "aulaSharp";
            Console.WriteLine("senha digitada: {senhaDigitada}");
            if (senhaCorreta == senhaDigitada)
            {
                Console.WriteLine("a senha esta correta");
            }
            else
            {
                Console.WriteLine("a senha esta incorreta");
            }

        }
    }
}
    

