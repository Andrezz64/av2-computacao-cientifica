using System.Text.Json;
using ProjetoAV2.Models;

namespace ProjetoAV2.Services
{
    public class ClassificadorProblemaInstancia
    {
        private readonly List<FraseItem> _itens;

        public ClassificadorProblemaInstancia()
        {
            const string json = @"[
  { ""texto"": ""O serviço X não responde quando clico no botão Y"", ""esperado"": ""P"" },
  { ""texto"": ""Usuário: joao, Ação: salvar, Arquivo: doc.txt"", ""esperado"": ""I"" },
  { ""texto"": ""Ao inserir dados inválidos o sistema trava"", ""esperado"": ""P"" },
  { ""texto"": ""Entrada: aabb, Resultado: rejeitado"", ""esperado"": ""I"" }
]";
            _itens = JsonSerializer.Deserialize<List<FraseItem>>(json) ?? new List<FraseItem>();
        }

        public (int corretos, int total) ExecutarClassificacao()
        {
            int corretos = 0, total = _itens.Count;
            Console.WriteLine($"Foram carregadas {total} linhas. Digite P para problema ou I para instância.");

            for (int i = 0; i < _itens.Count; i++)
            {
                var item = _itens[i];
                Console.WriteLine($"\nLinha {i + 1}: {item.texto}");
                
                string resposta = ObterResposta();
                bool acerto = resposta == item.esperado.ToUpper();
                
                if (acerto)
                {
                    Console.WriteLine("Correto.");
                    corretos++;
                }
                else
                {
                    Console.WriteLine($"Incorreto. Esperado: {item.esperado.ToUpper()}");
                }
            }

            return (corretos, total);
        }

        private string ObterResposta()
        {
            while (true)
            {
                Console.Write("Classifique (P/I): ");
                string resposta = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (resposta == "P" || resposta == "I") return resposta;
                Console.WriteLine("Entrada inválida. Use apenas P ou I.");
            }
        }
    }
}