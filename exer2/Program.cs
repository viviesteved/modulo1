namespace exer2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precoItem1 = 12.50;
            double precoItem2 = 5.99;
            double precoItem3 = 20.00;

            double valorTotal = precoItem1 + precoItem2 + precoItem3;

            Console.WriteLine($"Preço Item 1: {precoItem1}");
            Console.WriteLine($"Preço Item 2: {precoItem2}");
            Console.WriteLine($"Preço Item 3: {precoItem3:F2}");
            Console.WriteLine($"O valor total da compra é: {valorTotal:F2}");
        }
    }
}
