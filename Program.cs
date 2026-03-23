
using System;

namespace SimuladorD20
{
    class Program
    {
        static void Main(string[] args)
        {
            // Criamos um objeto "gerador" de números aleatórios
            Random gerador = new Random();

            Console.WriteLine("--- ROLAGEM DE DADO (T20) ---");
            Console.WriteLine("Pressione ENTER para rolar o seu D20...");
            Console.ReadLine();

            // O Next(1, 21) gera um número entre 1 e 20.
            // O primeiro número é inclusivo (1), o segundo é exclusivo (21).
            int resultado = gerador.Next(1, 21);

           Console.WriteLine("Bônus de Atributo:");
            int atributoExtra = int.Parse(Console.ReadLine());

            // Lógica de RPG: Crítico ou Falha Crítica
            if (resultado == 20)
            {
                Console.WriteLine("CRÍTICO! Você obteve um sucesso decisivo!");
            }
            else if (resultado == 1)
            {
                Console.WriteLine("FALHA CRÍTICA! Algo deu muito errado...");
            }
            else
            {
                Console.WriteLine("Rolagem concluída.");
            }

            Console.WriteLine($"Você da rolou: {resultado}");
            Console.WriteLine($"Você Total: {resultado+atributoExtra}");
        }
    }
}