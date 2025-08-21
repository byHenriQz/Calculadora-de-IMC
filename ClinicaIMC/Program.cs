using System;

namespace ClinicaIMC
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("=== Cálculo de IMC ===");
                Console.Write("Informe o peso (kg): ");
                string peso = Console.ReadLine();

                Console.Write("Informe a altura (m): ");
                string altura = Console.ReadLine();

                // Instancia a calculadora com validação
                var calculadora = new CalculadoraIMC(peso, altura);
                double imc = calculadora.CalcularIMC();

                // Classifica o IMC
                string classificacao = ClassificadorIMC.Classificar(imc);

                Console.WriteLine($"\nSeu IMC é: {imc}");
                Console.WriteLine($"Classificação: {classificacao}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nErro: {ex.Message}");
            }
        }
    }
}
