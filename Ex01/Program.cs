using System;

namespace Ex01_CalculateDiscount
{
    delegate decimal CalculateDiscount(decimal originalPrice);

    class Program
    {
        static decimal ApplyTenPercentDiscount(decimal price) => price * 0.90m;

        static void Main(string[] args)
        {
            Console.Write("Informe o preço original do produto: R$ ");
            string input = Console.ReadLine();

            if (!decimal.TryParse(input, out decimal originalPrice) || originalPrice < 0)
            {
                Console.WriteLine("Valor inválido. Encerrando.");
                return;
            }

            CalculateDiscount discount = ApplyTenPercentDiscount;
            decimal finalPrice = discount(originalPrice);

            Console.WriteLine($"\nPreço original : R$ {originalPrice:F2}");
            Console.WriteLine($"Desconto (10%) : R$ {originalPrice - finalPrice:F2}");
            Console.WriteLine($"Preço final    : R$ {finalPrice:F2}");
        }
    }
}
