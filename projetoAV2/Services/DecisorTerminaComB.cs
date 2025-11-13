using ProjetoAV2.Interfaces;

namespace ProjetoAV2.Services
{
    public class DecisorTerminaComB : IDecisor
    {
        public string Descricao => "L_fim_b — decide se a palavra termina com 'b'";

        public bool Decidir(string entrada)
        {
            return entrada.Length > 0 && entrada[^1] == 'b';
        }
    }
}