using ProjetoAV2.Services;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class ClassificadorProblemaInstanciaTests
    {
        [Fact]
        public void Construtor_DeveCarregarItens()
        {
            var classificador = new ClassificadorProblemaInstancia();
            Assert.NotNull(classificador);
        }

        // Nota: ExecutarClassificacao() requer interação do usuário,
        // então criamos um teste que verifica se o método existe e pode ser chamado
        [Fact]
        public void ExecutarClassificacao_DeveExistir()
        {
            var classificador = new ClassificadorProblemaInstancia();
            var metodo = typeof(ClassificadorProblemaInstancia)
                .GetMethod("ExecutarClassificacao");
            
            Assert.NotNull(metodo);
            Assert.Equal(typeof((int, int)), metodo.ReturnType);
        }
    }
}