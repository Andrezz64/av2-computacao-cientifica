using ProjetoAV2.Services;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class DecisorMultiplo3BTests
    {
        private readonly DecisorMultiplo3B _decisor = new();

        [Theory]
        [InlineData("", true)]      // 0 b's (múltiplo de 3)
        [InlineData("aaa", true)]   // 0 b's
        [InlineData("bbb", true)]   // 3 b's
        [InlineData("ababab", true)] // 3 b's
        [InlineData("b", false)]    // 1 b
        [InlineData("bb", false)]   // 2 b's
        [InlineData("bbbb", false)] // 4 b's
        [InlineData("abab", false)] // 2 b's
        public void Decidir_DeveRetornarCorreto(string entrada, bool esperado)
        {
            bool resultado = _decisor.Decidir(entrada);
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void Descricao_DeveRetornarTextoCorreto()
        {
            Assert.Contains("múltiplo de 3", _decisor.Descricao);
        }
    }
}