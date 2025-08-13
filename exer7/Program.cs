using System;
using System.ComponentModel.Design;

namespace exer7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- ação bitches ---");
            Console.WriteLine();

            Console.WriteLine("decisão simples");
            bool estaChovendo = true;
            bool fazSol = false;
            Console.WriteLine("estaChovendo?" + estaChovendo );
            Console.WriteLine($"faz sol? {fazSol}");
            
            if(estaChovendo)
            {
                Console.WriteLine("leve o guarda chuva!");
            }
            else if (fazSol)
            {
                Console.WriteLine("use oculos e bone");
            }
            else
            {
                Console.WriteLine("clima neutro, vista normal");
            }
            Console.WriteLine();
            Console.WriteLine("decisão com idade");

            int idade = 17;
             bool temConvite = true;

            Console.WriteLine($"idade: {idade}");
            Console.WriteLine($"tem convite?: {temConvite}");

            if (idade >= 18 && temConvite)
            {
                Console.WriteLine("voce pode entrar");
            }
            else if (temConvite)
            {
                Console.WriteLine("Voce pode entrar no clube mas precisa de responsavel");
            }
            else{
                Console.WriteLine("voce nao pode entrar!!!!!!!!!!");
            }

        }

         }
        }

   