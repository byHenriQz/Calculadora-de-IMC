using System;

namespace ClinicaIMC
{

    /// Classe responsável por classificar o IMC com base na OMS, padronizando os trabalhos.

    public static class ClassificadorIMC
    {
        public static string Classificar(double imc)
        {
            if (imc <= 0)
                throw new ArgumentException("IMC inválido. Valor deve ser positivo.");

            if (imc < 18.5)
                return "Abaixo do peso";
            if (imc < 25.0)
                return "Peso normal";
            if (imc < 30.0)
                return "Sobrepeso";
            if (imc < 35.0)
                return "Obesidade grau I";
            if (imc < 40.0)
                return "Obesidade grau II";

            return "Obesidade grau III (obesidade mórbida)";
        }
    }
}
