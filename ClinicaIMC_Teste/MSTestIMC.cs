using ClinicaIMC;
using Microsoft;
using ClinicaIMC_Teste;

namespace ClinicaIMC_Teste
{
    [TestClass]
    public sealed class MSTestIMC
    {
        [TestMethod]
        public void Teste_Calculo_IMC_MSTest()
        {
            double imcEsperado = 31.25; // Peso 80kg, Altura 1.60m

            // Como a CalculadoraIMC aceita somente string no construtor, passamos assim:
            CalculadoraIMC calculadora = new CalculadoraIMC("80", "1.60");

            double imcCalculado = calculadora.CalcularIMC();

            Assert.Equal(imcEsperado, imcCalculado);
        }

    }
}