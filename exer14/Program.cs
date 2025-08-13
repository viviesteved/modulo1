namespace exer14
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            Console.WriteLine($"A médias é: {DivideNumeros(7, 9 , 5 )}");

        }
        public static double DivideNumeros(double n1, double n2, double n3)
        {
           
            return (n1 + n2 + n3 ) / 3;
        }

    }
}
