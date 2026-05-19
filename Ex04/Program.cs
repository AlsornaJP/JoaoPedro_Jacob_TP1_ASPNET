using System;

namespace Ex04_TemperatureSensor
{
    public class TemperatureEventArgs : EventArgs
    {
        public double Temperature { get; }
        public TemperatureEventArgs(double temperature) => Temperature = temperature;
    }

    public class TemperatureSensor
    {
        private const double Limit = 100.0;
        public event EventHandler<TemperatureEventArgs> TemperatureExceeded;

        public void ReadTemperature(double temperature)
        {
            Console.WriteLine($"[Sensor] Leitura: {temperature:F1}°C");
            if (temperature > Limit)
                TemperatureExceeded?.Invoke(this, new TemperatureEventArgs(temperature));
        }
    }

    class Program
    {
        static void OnTemperatureExceeded(object sender, TemperatureEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"⚠  ALERTA: Temperatura crítica! {e.Temperature:F1}°C > 100°C");
            Console.ResetColor();
        }

        static void Main(string[] args)
        {
            var sensor = new TemperatureSensor();
            sensor.TemperatureExceeded += OnTemperatureExceeded;

            Console.WriteLine("=== Monitor de Temperatura Industrial ===");
            Console.WriteLine("Digite temperaturas (ou 'sair' para encerrar):\n");

            while (true)
            {
                Console.Write("Temperatura (°C): ");
                string input = Console.ReadLine();
                if (input?.Trim().ToLower() == "sair") break;
                if (double.TryParse(input, out double temp))
                    sensor.ReadTemperature(temp);
                else
                    Console.WriteLine("Entrada inválida.");
            }
        }
    }
}
