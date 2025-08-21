using ClinicaIMC;
using Xunit;

namespace ClinicaIMC_Teste
{
    public class UnitTestIMC
    {
        // --------------- Teste 1 -----------------------
        [Fact]
        public void Teste_Calculo_IMC()
        {
            double imcEsperado = 31.25; // Peso 80kg, Altura 1.60m

            // Como a CalculadoraIMC aceita somente string no construtor, passamos assim:
            CalculadoraIMC calculadora = new CalculadoraIMC("80", "1.60");

            double imcCalculado = calculadora.CalcularIMC();

            Assert.Equal(imcEsperado, imcCalculado);
        }
        [Fact]
        public void Teste_Calculo_IMC_Altura_Zero()
        {
            var ex = Assert.Throws<ArgumentException>(() => new CalculadoraIMC("80", "0"));
            Assert.Equal("Altura deve ser maior que zero.", ex.Message);
        }

        [Fact]
        public void Teste_Calculo_IMC_Peso_Zero()
        {
            var ex = Assert.Throws<ArgumentException>(() => new CalculadoraIMC("0", "1.60"));
            Assert.Equal("Peso deve ser maior que zero.", ex.Message);
        }

        [Fact]
        public void Teste_Calculo_IMC_Com_Negativo()
        {
            var ex = Assert.Throws<ArgumentException>(() => new CalculadoraIMC("-70", "1.60"));
            Assert.Equal("Só podem ser inseridos números positivos.", ex.Message);
        }

        [Fact]
        public void Teste_Calculo_IMC_Com_Caracteres()
        {
            var ex = Assert.Throws<FormatException>(() => new CalculadoraIMC("abc", "1.60"));
            Assert.Equal("Insira apenas números positivos.", ex.Message);
        }


        // --------------- Teste 2 -----------------------
        [Theory]
        [InlineData("50", "1.70", "Abaixo do peso")]
        [InlineData("65", "1.70", "Peso normal")]
        [InlineData("120", "1.70", "Obesidade grau III (obesidade mórbida)")]
        public void Teste_Categoria_IMC(string peso, string altura, string categoriaEsperada)
        {
            CalculadoraIMC calculadora = new CalculadoraIMC(peso, altura);

            double imc = calculadora.CalcularIMC();

            string categoriaCalculada = ClassificadorIMC.Classificar(imc);

            Assert.Equal(categoriaEsperada, categoriaCalculada);
        }

        [Fact]
        public void Teste_Classificacao_IMC_Negativo()
        {
            var resultado = ClassificadorIMC.Classificar(-5);
            Assert.Equal("IMC inválido. Valores devem ser positivos.", resultado);
        }
    }
}

