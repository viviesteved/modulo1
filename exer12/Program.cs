namespace exer12
    internal class Program
    {
        static void Main(string[] args)
        {
            string usuarioCorreto = "aluno";
            string senhaCorreta = "1234";

            string usuarioDigitado;
            string senhaDigitada;

            do
            {
                Console.Write("Digite o usuário: ");
                usuarioDigitado = Console.ReadLine();

                Console.Write("Digite a senha: ");
                senhaDigitada = Console.ReadLine();

                if (usuarioDigitado != usuarioCorreto || senhaDigitada != senhaCorreta)
                {
                    Console.WriteLine("Usuário ou senha inválidos. Tente novamente.\n");
                }

            } while (usuarioDigitado != usuarioCorreto || senhaDigitada != senhaCorreta);
         
            Console.WriteLine($"Login efetuado com sucesso! Bem-vindo(a), {usuarioDigitado}.");
        }
    }
}