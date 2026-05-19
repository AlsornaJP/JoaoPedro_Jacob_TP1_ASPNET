using System;

namespace Ex11_StringDelegates
{
    class Program
    {
        static string Concatenate(string firstName, string lastName) => $"{firstName} {lastName}";
        static string ToUpperCase(string input) => input.ToUpper();
        static string RemoveSpaces(string input) => input.Replace(" ", "");

        static void Main(string[] args)
        {
            Console.Write("Nome: ");
            string firstName = Console.ReadLine()?.Trim() ?? "João";

            Console.Write("Sobrenome: ");
            string lastName = Console.ReadLine()?.Trim() ?? "Silva";

            Func<string, string, string> concat = Concatenate;
            string fullName = concat(firstName, lastName);
            Console.WriteLine($"\n1. Concatenado : '{fullName}'");

            Func<string, string> toUpper  = ToUpperCase;
            Func<string, string> noSpaces = RemoveSpaces;

            string upperResult    = toUpper(fullName);
            Console.WriteLine($"2. Maiúsculas  : '{upperResult}'");

            string noSpaceResult  = noSpaces(upperResult);
            Console.WriteLine($"3. Sem espaços : '{noSpaceResult}'");

            Console.WriteLine("\n--- Análise: Multicast Func ---");
            Func<string, string> pipeline = toUpper;
            pipeline += noSpaces;
            string multicastResult = pipeline(fullName);
            Console.WriteLine($"Resultado multicast : '{multicastResult}'");
            Console.WriteLine("Apenas o retorno do ÚLTIMO método (RemoveSpaces) é considerado.");
        }
    }
}
