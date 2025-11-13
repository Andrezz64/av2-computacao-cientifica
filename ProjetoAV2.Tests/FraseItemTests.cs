using ProjetoAV2.Models;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class FraseItemTests
    {
        [Fact]
        public void Construtor_DeveInicializarPropriedades()
        {
            var item = new FraseItem();
            
            Assert.Equal(string.Empty, item.texto);
            Assert.Equal(string.Empty, item.esperado);
        }

        [Fact]
        public void Propriedades_DevemPermitirAtribuicao()
        {
            var item = new FraseItem
            {
                texto = "Teste de problema",
                esperado = "P"
            };

            Assert.Equal("Teste de problema", item.texto);
            Assert.Equal("P", item.esperado);
        }
    }
}