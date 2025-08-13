namespace exer1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nome = "Vitoria";
            int idade = 16;
            double peso = 50;
            bool animal = true;

            Console.WriteLine($"Meu Nome: {nome}");
            Console.WriteLine($"Minha Idade: {idade}");
            Console.WriteLine($"Meu Peso: {peso:F2}");
            Console.WriteLine($"Tenho animal de estimação?: {animal}");
        }
    }
    }
}
