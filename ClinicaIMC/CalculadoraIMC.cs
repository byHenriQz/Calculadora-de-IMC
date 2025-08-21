using System;
using System.Globalization;

namespace ClinicaIMC
{
  
    /// Classe que valida os dados e calcula o IMC.
 
    public class CalculadoraIMC
    {
        public double Peso { get; private set; }
        public double Altura { get; private set; }

        public CalculadoraIMC(string pesoInput, string alturaInput)
        {
            Peso = ValidarEntrada(pesoInput, "peso");
            Altura = ValidarEntrada(alturaInput, "altura");
        }

     
        /// Fazendo o Calculo do IMC a hora triste pro ser humano
      
        public double CalcularIMC()
        {
            if (Altura <= 0)
                throw new ArgumentException("Altura deve ser maior que zero.");
            if (Peso <= 0)
                throw new ArgumentException("Peso deve ser maior que zero.");

            double imc = Peso / (Altura * Altura);
            return Math.Round(imc, 2);
        }

      
        /// Valida e converte uma string para double, impedindo letras, negativos ou vazios, realizei o famoso Poo certinho viuuu
    
        private double ValidarEntrada(string input, string campo)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException($"Campo {campo} não pode estar vazio.");

            // Tenta converter o texto para número (com cultura invariante para "." ou ",")
            if (!double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
                throw new ArgumentException($"Insira apenas números válidos no campo {campo}.");

            if (valor <= 0)
                throw new ArgumentException($"{campo.First().ToString().ToUpper() + campo.Substring(1)} deve ser maior que zero.");

            return valor;
        }
    }
}
