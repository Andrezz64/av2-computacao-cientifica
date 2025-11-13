using ProjetoAV2.Services;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class ReconhecedorSemiDecisorTests
    {
        private readonly ReconhecedorSemiDecisor _reconhecedor = new();

        [Theory]
        [InlineData("", true)]      // a^0 b^0
        [InlineData("ab", true)]    // a^1 b^1
        [InlineData("aabb", true)]  // a^2 b^2
        [InlineData("aaabbb", true)] // a^3 b^3
        public void Reconhecer_PalavrasValidas_DeveAceitar(string entrada, bool esperado)
        {
            bool? resultado = _reconhecedor.Reconhecer(entrada, 100, out _);
            Assert.Equal(esperado, resultado);
        }

        [Theory]
        [InlineData("ba", false)]    // formato inválido
        [InlineData("abab", false)]  // formato inválido
        public void Reconhecer_PalavrasInvalidas_DeveRejeitar(string entrada, bool esperado)
        {
            bool? resultado = _reconhecedor.Reconhecer(entrada, 100, out _);
            Assert.Equal(esperado, resultado);
        }

        [Theory]
        [InlineData("a")]     // a^1 b^0 - pode não terminar
        [InlineData("b")]     // a^0 b^1 - pode não terminar  
        [InlineData("aab")]   // a^2 b^1 - pode não terminar
        [InlineData("abb")]   // a^1 b^2 - pode não terminar
        public void Reconhecer_PalavrasQuePodemNaoTerminar_DeveRetornarNull(string entrada)
        {
            bool? resultado = _reconhecedor.Reconhecer(entrada, 10, out _);
            Assert.Null(resultado);
        }

        [Fact]
        public void Reconhecer_ComLimitePassos_DeveInterromper()
        {
            bool? resultado = _reconhecedor.Reconhecer("aab", 1, out int passos);
            Assert.Null(resultado);
            Assert.True(passos <= 2); // Implementação pode usar até 2 passos antes de interromper
        }

        [Fact]
        public void Descricao_DeveRetornarTextoCorreto()
        {
            Assert.Contains("a^n b^n", _reconhecedor.Descricao);
        }
    }
}