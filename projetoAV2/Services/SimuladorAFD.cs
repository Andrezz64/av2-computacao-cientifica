using ProjetoAV2.Models;

namespace ProjetoAV2.Services
{
    public class SimuladorAFD
    {
        private readonly AFD _afd;

        public SimuladorAFD()
        {
            _afd = new AFD
            {
                Estados = new List<string> { "q0", "q1" },
                Alfabeto = new List<char> { 'a', 'b' },
                EstadoInicial = "q0",
                EstadosFinais = new HashSet<string> { "q0" },
                Transicoes = new Dictionary<(string, char), string>
                {
                    [("q0", 'a')] = "q1",
                    [("q0", 'b')] = "q0",
                    [("q1", 'a')] = "q0",
                    [("q1", 'b')] = "q1",
                }
            };
        }

        public string Descricao => "AFD: reconhece palavras com número de 'a' par.";

        public bool Simular(string entrada)
        {
            string atual = _afd.EstadoInicial;
            Console.WriteLine($"Estado inicial: {atual}");

            foreach (char simbolo in entrada)
            {
                if (!_afd.Transicoes.ContainsKey((atual, simbolo)))
                {
                    Console.WriteLine($"Transição indefinida ({atual}, {simbolo}) -> rejeitado");
                    return false;
                }
                
                atual = _afd.Transicoes[(atual, simbolo)];
                Console.WriteLine($"Consumiu '{simbolo}' → estado atual: {atual}");
            }

            bool aceita = _afd.EstadosFinais.Contains(atual);
            Console.WriteLine(aceita 
                ? $"\nPalavra aceita (estado final: {atual})."
                : $"\nPalavra rejeitada (estado final: {atual}).");
            
            return aceita;
        }
    }
}