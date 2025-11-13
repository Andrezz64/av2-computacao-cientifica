using ProjetoAV2.Services;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class DecisorTerminaComBTests
    {
        private readonly DecisorTerminaComB _decisor = new();

        [Theory]
        [InlineData("b", true)]
        [InlineData("ab", true)]
        [InlineData("aab", true)]
        [InlineData("bbb", true)]
        [InlineData("a", false)]
        [InlineData("ba", false)]
        [InlineData("", false)]
        public void Decidir_DeveRetornarCorreto(string entrada, bool esperado)
        {
            bool resultado = _decisor.Decidir(entrada);
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void Descricao_DeveRetornarTextoCorreto()
        {
            Assert.Contains("termina com 'b'", _decisor.Descricao);
        }
    }
}