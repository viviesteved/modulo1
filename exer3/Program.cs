namespace exer3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nomeProfissional = "João Programador";
            string emailContato = "joao.prog@exemplo.com";
            int AnoNascimento = 2007;
            bool estaDisponivel = true;

            int idade = DateTime.Now.Year - AnoNascimento;

            Console.WriteLine("Cartão de visita digital");
            Console.WriteLine($"Nome: {nomeProfissional}");
            Console.WriteLine($"Email: {emailContato}");
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine($"Status: {(estaDisponivel ? "Está disponível" : "Está disponível")}");

            estaDisponivel = false;

            Console.WriteLine();
            Console.WriteLine("Status Atualizado");
            Console.WriteLine($"Nome: {nomeProfissional}");
            Console.WriteLine($"Email: {emailContato}");
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine($"Status: {(estaDisponivel ? "Está disponível" : "Não está disponível")}");
        }
    }
}
