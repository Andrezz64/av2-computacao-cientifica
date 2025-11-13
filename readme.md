# Projeto AV2 - Computação Científica

## Alunos

- Andre Felipe Melo de Oliveira - 06003175
- Paulo Eduardo Lucas - 06002071
- Pedro Pereira Dias - 06003504

## Descrição Geral

Este projeto implementa, em C# (.NET 9), cinco itens práticos sobre decidibilidade, reconhecimento e autômatos finitos determinísticos (AFD), seguindo princípios de Programação Orientada a Objetos e padrões de projeto.

## Arquitetura do Projeto

O projeto foi refatorado seguindo os princípios SOLID e padrões de projeto:

### Estrutura de Diretórios

```
ProjetoAV2/
│
├── Models/                  # Modelos de dados
│   ├── AFD.cs              # Modelo do Autômato Finito Determinístico
│   └── FraseItem.cs        # Modelo para itens de classificação
│
├── Interfaces/             # Contratos e abstrações
│   └── IDecisor.cs         # Interface para decisores (Strategy Pattern)
│
├── Services/               # Lógica de negócio
│   ├── ClassificadorProblemaInstancia.cs
│   ├── DecisorTerminaComB.cs
│   ├── DecisorMultiplo3B.cs
│   ├── ReconhecedorSemiDecisor.cs
│   ├── DetectorLoop.cs
│   ├── SimuladorAFD.cs
│   └── MenuPrincipal.cs    # Orquestrador principal
│
├── Utils/                  # Utilitários
│   └── ValidadorEntrada.cs # Validações de entrada
│
├── Program.cs              # Ponto de entrada da aplicação
├── projetoAV2.csproj      # Configuração do projeto .NET
└── bin/, obj/             # Arquivos de build

```

## Itens da Avaliação

### Item 1 — Problema × Instância

- **Classe**: `ClassificadorProblemaInstancia`
- Carrega frases de um JSON embutido
- Usuário classifica cada uma como (P) problema ou (I) instância
- Ao final, mostra acertos, erros e total

### Item 2 — Decisores (L_fim_b e L_mult3_b)

- **Classes**: `DecisorTerminaComB`, `DecisorMultiplo3B`
- Dois decisores sobre Σ = {a, b}
- L_fim_b: reconhece cadeias que terminam em b
- L_mult3_b: reconhece cadeias com número de b múltiplo de 3
- Ambos sempre terminam e retornam "sim" ou "não"

### Item 3 — Reconhecedor que pode não terminar

- **Classe**: `ReconhecedorSemiDecisor`
- Descreve no console a linguagem a ser reconhecida
- Implementa execução que pode não finalizar
- Permite definir limite de passos
- Registra no console quando a execução foi interrompida

### Item 4 — Detector ingênuo de loop + reflexão

- **Classe**: `DetectorLoop`
- Executa processo passo a passo e registra estados
- Detecta possível repetição de estado (loop)
- Limite de passos configurável
- Exibe reflexão sobre falsos positivos e negativos

### Item 5 — Simulador de AFD

- **Classes**: `SimuladorAFD`, `AFD`
- Define um AFD simples em código sobre Σ = {a, b}
- Mostra o estado atual a cada símbolo consumido
- Ao final, informa se a cadeia é aceita ou rejeitada

## Como Executar

1. Certifique-se de ter o .NET 9 instalado
2. Navegue até o diretório do projeto
3. Execute: `dotnet run`
4. Siga as instruções do menu interativo
