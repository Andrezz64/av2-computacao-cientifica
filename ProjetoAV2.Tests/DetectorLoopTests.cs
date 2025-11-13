using ProjetoAV2.Services;
using Xunit;

namespace ProjetoAV2.Tests
{
    public class DetectorLoopTests
    {
        [Fact]
        public void ExecutarDeteccao_DeveExistir()
        {
            var detector = new DetectorLoop();
            var metodo = typeof(DetectorLoop).GetMethod("ExecutarDeteccao");
            
            Assert.NotNull(metodo);
            Assert.Equal(typeof(void), metodo.ReturnType);
        }

        [Fact]
        public void Construtor_DeveCriarInstancia()
        {
            var detector = new DetectorLoop();
            Assert.NotNull(detector);
        }

        // Teste que verifica se o método não lança exceção
        [Fact]
        public void ExecutarDeteccao_ComLimiteValido_NaoDeveLancarExcecao()
        {
            var detector = new DetectorLoop();
            var exception = Record.Exception(() => detector.ExecutarDeteccao(5));
            Assert.Null(exception);
        }
    }
}