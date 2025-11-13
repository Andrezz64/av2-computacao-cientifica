namespace ProjetoAV2.Services
{
    public class DetectorLoop
    {
        public void ExecutarDeteccao(int limite)
        {
            var estado = (contador: 0, etiqueta: "S");
            var visitados = new HashSet<string>();

            for (int passo = 1; passo <= limite; passo++)
            {
                string representacao = EstadoParaChave(estado);
                
                if (visitados.Contains(representacao))
                {
                    Console.WriteLine($"Passo {passo}: Estado repetido -> possível laço. Estado: {representacao}");
                }
                else
                {
                    visitados.Add(representacao);
                    Console.WriteLine($"Passo {passo}: Estado novo -> {representacao}");
                }

                estado.contador++;
                if (estado.contador % 3 == 0)
                    estado.etiqueta = estado.etiqueta == "S" ? "T" : "S";
            }

            Console.WriteLine("\nFim da execução (limite atingido).");
        }

        private string EstadoParaChave((int contador, string etiqueta) estado) => 
            $"c={estado.contador};et={estado.etiqueta}";
    }
}