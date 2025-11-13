using ProjetoAV2.Interfaces;

namespace ProjetoAV2.Services
{
    public class DecisorMultiplo3B : IDecisor
    {
        public string Descricao => "L_mult3_b — decide se o número de 'b' é múltiplo de 3";

        public bool Decidir(string entrada)
        {
            int contador = entrada.Count(c => c == 'b');
            return contador % 3 == 0;
        }
    }
}