using System;

namespace Ex03_AreaCalc
{
    class Program
    {
        static void Main(string[] args)
        {
            Func<double, double, double> calculateArea = (b, h) => b * h;

            Console.Write("Informe a base do retângulo (m): ");
            if (!double.TryParse(Console.ReadLine(), out double baseValue) || baseValue <= 0)
            { Console.WriteLine("Valor inválido para a base."); return; }

            Console.Write("Informe a altura do retângulo (m): ");
            if (!double.TryParse(Console.ReadLine(), out double height) || height <= 0)
            { Console.WriteLine("Valor inválido para a altura."); return; }

            double area = calculateArea(baseValue, height);
            Console.WriteLine($"\nBase   : {baseValue:F2} m");
            Console.WriteLine($"Altura : {height:F2} m");
            Console.WriteLine($"Área   : {area:F2} m²");
        }
    }
}
