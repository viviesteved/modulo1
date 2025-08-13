namespace FabricaDeRobos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BoasVindas();

            Console.WriteLine($"a soma de 5 + 10 é {SomaNumeros (5, 10)}");
            Console.WriteLine("Método - ExibirMensagemPersonalizada()");
            string nomeUsuario = "Vitoria EF";
            string mensagem = "Tenha um otimo dia";

            ExibirMensagemPersonalizada(nomeUsuario, mensagem);
            Console.WriteLine($"0 {nomeUsuario} é maior de idade?");
            int idade = 19;
            bool isMaiorIdade = VerificarMaioridade(idade);

            Console.WriteLine($"o {nomeUsuario} é maior de idade {isMaiorIdade}");
          
          
        }
        public static void BoasVindas()
        {
            Console.WriteLine("Bem Vindos a frabica de robos");
            Console.WriteLine("vamos criar robo personalizado para voce");
        }
        public static int SomaNumeros(int n1, int n2)
        {
            int resultado = n1 + n2;
            return resultado;
        }
        public static void ExibirMensagemPersonalizada(string nome, string msg)
        {
            Console.WriteLine($"Bem Vindos{nome} a frabica de robos");
            Console.WriteLine(msg);
        }
        public static bool VerificarMaioridade(int idade)
        {
       if (idade >= 18)
            {
                return true;
            }
       else
            {
                return false;
            }

        }

    }
}
