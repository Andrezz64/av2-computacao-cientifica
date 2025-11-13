using ProjetoAV2.Services;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class SimuladorAFDTests
    {
        private readonly SimuladorAFD _simulador = new();

        [Theory]
        [InlineData("", true)]      // 0 a's (par)
        [InlineData("aa", true)]    // 2 a's (par)
        [InlineData("aaaa", true)]  // 4 a's (par)
        [InlineData("bb", true)]    // 0 a's (par)
        [InlineData("aabb", true)]  // 2 a's (par)
        [InlineData("baba", true)]  // 2 a's (par)
        public void Simular_NumeroParDeAs_DeveAceitar(string entrada, bool esperado)
        {
            bool resultado = _simulador.Simular(entrada);
            Assert.Equal(esperado, resultado);
        }

        [Theory]
        [InlineData("a", false)]     // 1 a (ímpar)
        [InlineData("aaa", false)]   // 3 a's (ímpar)
        [InlineData("aaaaa", false)] // 5 a's (ímpar)
        [InlineData("ababa", false)] // 3 a's (ímpar)
        [InlineData("bab", false)]   // 1 a (ímpar)
        public void Simular_NumeroImparDeAs_DeveRejeitar(string entrada, bool esperado)
        {
            bool resultado = _simulador.Simular(entrada);
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void Descricao_DeveRetornarTextoCorreto()
        {
            Assert.Contains("número de 'a' par", _simulador.Descricao);
        }
    }
}