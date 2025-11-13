using ProjetoAV2.Utils;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class ValidadorEntradaTests
    {
        [Theory]
        [InlineData("", true)]
        [InlineData("a", true)]
        [InlineData("b", true)]
        [InlineData("ab", true)]
        [InlineData("ba", true)]
        [InlineData("aabb", true)]
        [InlineData("bbaa", true)]
        public void ValidarSigmaAB_EntradasValidas_DeveRetornarTrue(string entrada, bool esperado)
        {
            bool resultado = ValidadorEntrada.ValidarSigmaAB(entrada);
            Assert.Equal(esperado, resultado);
        }

        [Theory]
        [InlineData("c", false)]
        [InlineData("abc", false)]
        [InlineData("1", false)]
        [InlineData("a1b", false)]
        [InlineData("A", false)]
        [InlineData("aB", false)]
        public void ValidarSigmaAB_EntradasInvalidas_DeveRetornarFalse(string entrada, bool esperado)
        {
            bool resultado = ValidadorEntrada.ValidarSigmaAB(entrada);
            Assert.Equal(esperado, resultado);
        }
    }
}