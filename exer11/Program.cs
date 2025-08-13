namespace exer11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double totalCompra = 0.0;
            char continuarComprando = 's';

            while (continuarComprando == 's')
            {
                Console.Write("Digite o preço do item: ");
                totalCompra = totalCompra + Convert.ToDouble(Console.ReadLine());
                Console.Write("Deseja adicionar mais itens? Digite 's' para sim e 'n' para não: ");
                continuarComprando = Convert.ToChar(Console.Readline().ToLower());
            }

            Console.WriteLine("Total da sua compra: R$ " + totalCompra.ToString("F2"));
        }
    }
}
    