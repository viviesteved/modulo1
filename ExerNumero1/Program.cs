namespace ExerNumero4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int quantidadeSalagado = 2;
            double precoSalgado = 3.50;

            int quantidadRefri = 1;
            double precoRefri = 4.00;

            double custoSalgado = quantidadeSalagado * precoSalgado;
            double custoRefri = quantidadRefri * precoRefri;
            double custoTotal = custoSalgado + custoRefri;
            Console.WriteLine($"custo salgadinho: R$ {custoSalgado:F2}");
            Console.WriteLine($"custo refri: R$ {custoRefri:F2}");
            Console.WriteLine($"custo total: R$ {custoTotal:F2}");



        }
    }
}

