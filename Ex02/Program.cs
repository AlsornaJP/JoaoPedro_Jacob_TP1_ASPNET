using System;
using System.Collections.Generic;

namespace Ex02_MultilingualAction
{
    class Program
    {
        static void WelcomePortuguese(string name) =>
            Console.WriteLine($"Bem-vindo(a), {name}! É um prazer ter você aqui.");

        static void WelcomeEnglish(string name) =>
            Console.WriteLine($"Welcome, {name}! We are glad to have you here.");

        static void WelcomeSpanish(string name) =>
            Console.WriteLine($"¡Bienvenido(a), {name}! Es un placer tenerte aquí.");

        static void Main(string[] args)
        {
            Console.Write("Digite seu nome: ");
            string name = Console.ReadLine() ?? "Visitante";

            Console.WriteLine("\nEscolha o idioma:");
            Console.WriteLine("  1 – Português");
            Console.WriteLine("  2 – Inglês");
            Console.WriteLine("  3 – Espanhol");
            Console.Write("Opção: ");
            string option = Console.ReadLine() ?? "";

            Action<string> selectedAction = option switch
            {
                "1" => WelcomePortuguese,
                "2" => WelcomeEnglish,
                "3" => WelcomeSpanish,
                _   => null
            };

            if (selectedAction == null) { Console.WriteLine("Opção inválida."); return; }

            Console.WriteLine();
            selectedAction(name);
        }
    }
}
