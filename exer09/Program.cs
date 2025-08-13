namespace exer09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tipoTrajeto = 2;
            switch (tipoTrajeto)
            {
                case 1:
                    Console.WriteLine("tipo de trajeto: Curto");
                    Console.WriteLine("Sugestão: Vá a pé ou de bicicleta.");
                    break;
                case 2:
                    Console.WriteLine("tipo de trajeto: Médio");
                    Console.WriteLine("Sugestão: Use transporte público ou carro.");
                    break;
                case 3:
                    Console.WriteLine("tipo de trajeto: Longo");
                    Console.WriteLine("Sugestão: Considere avião ou ônibus de viagem.");
                    break;
                default:
                    Console.WriteLine("Tipo de trajeto inválido. Por favor, escolha 1, 2 ou 3.");
                    break;
            }
        }
    }
}
