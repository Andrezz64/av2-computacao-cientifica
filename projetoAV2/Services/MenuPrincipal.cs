using ProjetoAV2.Interfaces;
using ProjetoAV2.Utils;

namespace ProjetoAV2.Services
{
    public class MenuPrincipal
    {
        private readonly ClassificadorProblemaInstancia _classificador;
        private readonly List<IDecisor> _decisores;
        private readonly ReconhecedorSemiDecisor _reconhecedor;
        private readonly DetectorLoop _detectorLoop;
        private readonly SimuladorAFD _simuladorAFD;

        public MenuPrincipal()
        {
            _classificador = new ClassificadorProblemaInstancia();
            _decisores = new List<IDecisor>
            {
                new DecisorTerminaComB(),
                new DecisorMultiplo3B()
            };
            _reconhecedor = new ReconhecedorSemiDecisor();
            _detectorLoop = new DetectorLoop();
            _simuladorAFD = new SimuladorAFD();
        }

        public void Executar()
        {
            while (true)
            {
                ExibirMenu();
                int opcao = ObterOpcao();
                
                if (opcao == 0) return;
                
                ExecutarItem(opcao);
                Console.WriteLine("\nPressione ENTER para voltar ao menu.");
                Console.ReadLine();
            }
        }

        private void ExibirMenu()
        {
            
            Console.WriteLine("=== Projeto AV2 - Menu principal ===");
            Console.WriteLine("1) Item 1 — problema × instância por JSON");
            Console.WriteLine("2) Item 2 — decidíveis: L_fim_b e L_mult3_b");
            Console.WriteLine("3) Item 3 — reconhecedor que pode não terminar");
            Console.WriteLine("4) Item 4 — detector ingênuo de loop + reflexão");
            Console.WriteLine("5) Item 5 — simulador de AFD de casos fixos");
            Console.WriteLine("0) Sair");
        }

        private int ObterOpcao()
        {
            while (true)
            {
                Console.Write("Escolha uma opção (0-5): ");
                string? entrada = Console.ReadLine();
                if (int.TryParse(entrada, out int opcao) && opcao >= 0 && opcao <= 5)
                    return opcao;
                Console.WriteLine("Entrada inválida. Pressione ENTER para continuar.");
                Console.ReadLine();
            }
        }

        private void ExecutarItem(int item)
        {
            switch (item)
            {
                case 1: ExecutarItem1(); break;
                case 2: ExecutarItem2(); break;
                case 3: ExecutarItem3(); break;
                case 4: ExecutarItem4(); break;
                case 5: ExecutarItem5(); break;
            }
        }

        private void ExecutarItem1()
        {
            Console.Clear();
            Console.WriteLine("Item 1 — Classificar frases como Problema (P) ou Instância (I)");
            var (corretos, total) = _classificador.ExecutarClassificacao();
            Console.WriteLine($"\nResultado: {corretos}/{total} acertos — {total - corretos} erros.");
        }

        private void ExecutarItem2()
        {
            Console.Clear();
            Console.WriteLine("Item 2 — Decisores (terminam sempre) sobre Σ={a,b}");
            
            while (true)
            {
                for (int i = 0; i < _decisores.Count; i++)
                    Console.WriteLine($"{i + 1}) {_decisores[i].Descricao}");
                Console.WriteLine("0) Voltar");
                
                Console.Write("Escolha: ");
                if (!int.TryParse(Console.ReadLine(), out int opcao) || opcao < 0 || opcao > _decisores.Count)
                {
                    Console.WriteLine("Entrada inválida.");
                    continue;
                }
                
                if (opcao == 0) break;

                Console.Write("Entre uma palavra sobre Σ={a,b}: ");
                string entrada = (Console.ReadLine() ?? "").Trim();
                
                if (!ValidadorEntrada.ValidarSigmaAB(entrada))
                {
                    Console.WriteLine("Entrada inválida: use apenas 'a' e 'b'.");
                    continue;
                }

                var decisor = _decisores[opcao - 1];
                bool resultado = decisor.Decidir(entrada);
                Console.WriteLine(resultado ? "SIM" : "NÃO");
            }
        }

        private void ExecutarItem3()
        {
            Console.Clear();
            Console.WriteLine("Item 3 — Reconhecedor que pode NÃO terminar");
            Console.WriteLine($"Linguagem alvo: {_reconhecedor.Descricao}");
            
            Console.Write("Digite a palavra a ser testada: ");
            string entrada = (Console.ReadLine() ?? "").Trim();
            
            if (!ValidadorEntrada.ValidarSigmaAB(entrada))
            {
                Console.WriteLine("Entrada inválida: use apenas 'a' e 'b'.");
                return;
            }

            int limite = ValidadorEntrada.LerInteiro("Defina um limite de passos (int positivo) para abortar a busca: ", 1, 1000000);
            Console.WriteLine("Executando reconhecedor semi-decidível...\n");

            bool? resultado = _reconhecedor.Reconhecer(entrada, limite, out int passos);
            
            if (resultado == true)
                Console.WriteLine($"ACEITA — reconhecedor encontrou prova em {passos} passos.");
            else if (resultado == false)
                Console.WriteLine($"REJEITA — reconhecedor provou que não pertence em {passos} passos.");
            else
                Console.WriteLine($"EXECUÇÃO INTERROMPIDA ({passos} passos) — sem conclusão.");
        }

        private void ExecutarItem4()
        {
            Console.Clear();
            Console.WriteLine("Item 4 — Detector ingênuo de laço + reflexão");
            int limite = ValidadorEntrada.LerInteiro("Defina limite de passos (int positivo): ", 1, 1000000);
            _detectorLoop.ExecutarDeteccao(limite);
        }

        private void ExecutarItem5()
        {
            Console.Clear();
            Console.WriteLine("Item 5 — Simulador de AFD (Σ={a,b})");
            Console.WriteLine(_simuladorAFD.Descricao);
            
            Console.Write("Digite a palavra sobre Σ={a,b}: ");
            string entrada = (Console.ReadLine() ?? "").Trim();
            
            if (!ValidadorEntrada.ValidarSigmaAB(entrada))
            {
                Console.WriteLine("Entrada inválida.");
                return;
            }

            _simuladorAFD.Simular(entrada);
        }
    }
}