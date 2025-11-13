using ProjetoAV2.Models;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class AFDTests
    {
        [Fact]
        public void Construtor_DeveInicializarPropriedades()
        {
            var afd = new AFD();
            
            Assert.NotNull(afd.Estados);
            Assert.NotNull(afd.Alfabeto);
            Assert.NotNull(afd.EstadosFinais);
            Assert.NotNull(afd.Transicoes);
            Assert.Equal(string.Empty, afd.EstadoInicial);
        }

        [Fact]
        public void Propriedades_DevemPermitirAtribuicao()
        {
            var afd = new AFD
            {
                Estados = new List<string> { "q0", "q1" },
                Alfabeto = new List<char> { 'a', 'b' },
                EstadoInicial = "q0",
                EstadosFinais = new HashSet<string> { "q0" },
                Transicoes = new Dictionary<(string, char), string>
                {
                    [("q0", 'a')] = "q1"
                }
            };

            Assert.Equal(2, afd.Estados.Count);
            Assert.Equal(2, afd.Alfabeto.Count);
            Assert.Equal("q0", afd.EstadoInicial);
            Assert.Single(afd.EstadosFinais);
            Assert.Single(afd.Transicoes);
        }
    }
}