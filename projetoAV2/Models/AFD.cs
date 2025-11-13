namespace ProjetoAV2.Models
{
    public class AFD
    {
        public List<string> Estados { get; set; } = new();
        public List<char> Alfabeto { get; set; } = new();
        public string EstadoInicial { get; set; } = string.Empty;
        public HashSet<string> EstadosFinais { get; set; } = new();
        public Dictionary<(string, char), string> Transicoes { get; set; } = new();
    }
}