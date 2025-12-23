using System;
using System.Threading;

namespace Stopwatch
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("S = Segundos => 10s = 10 segundos");
            Console.WriteLine("M = Minutos => 1m = 1 minuto");
            Console.WriteLine("0 = sair");
            Console.WriteLine("quanto tempo deseja contar");

            string dado = Console.ReadLine().ToLower();
            char tipo = char.Parse(dado.Substring(dado.Length - 1, 1));
            int duracaoTempo = int.Parse(dado.Substring(0, dado.Length - 1));
            int multiplicador = 1;

            if (tipo == 'm')
                multiplicador = 60;

            if (duracaoTempo == 0)
                System.Environment.Exit(0);

            Start(duracaoTempo * multiplicador);
        }

        static void Start(int tempo)
        {
            int horaAtual = 0;

            while (horaAtual != tempo)
            {
                Console.Clear();
                horaAtual++;
                Console.WriteLine(horaAtual);
                Thread.Sleep(1000);
            }

            Console.Clear();
            Console.WriteLine("Stopwatch finalizado...");
            Thread.Sleep(2500);
            Menu();
        }
    }
}