# Projeto de Testes - AV2 Computação Científica

Este projeto contém testes unitários para validar todas as funcionalidades do projeto principal.

## Estrutura dos Testes

### Testes de Decisores
- **DecisorTerminaComBTests**: Valida se palavras terminam com 'b'
- **DecisorMultiplo3BTests**: Valida se número de 'b' é múltiplo de 3

### Testes de Reconhecimento
- **ReconhecedorSemiDecisorTests**: Valida reconhecimento de L = {a^n b^n | n >= 0}
- **SimuladorAFDTests**: Valida AFD que reconhece número par de 'a's

### Testes de Utilitários
- **ValidadorEntradaTests**: Valida entrada sobre alfabeto Σ={a,b}
- **DetectorLoopTests**: Valida detector de loops
- **ClassificadorProblemaInstanciaTests**: Valida classificador

### Testes de Modelos
- **AFDTests**: Valida modelo de Autômato Finito Determinístico
- **FraseItemTests**: Valida modelo de itens de classificação

## Como Executar

### Opção 1: Script Automático
```bash
# Na raiz do projeto
executar-testes.bat
```

### Opção 2: Comandos Manuais
```bash
cd ProjetoAV2.Tests
dotnet restore
dotnet test
```

### Opção 3: Testes Específicos
```bash
# Testar apenas uma classe
dotnet test --filter "DecisorTerminaComBTests"

# Testar apenas um método
dotnet test --filter "Decidir_DeveRetornarCorreto"
```

## Cobertura de Testes

Os testes cobrem:
- ✅ Casos válidos e inválidos
- ✅ Casos extremos (strings vazias, limites)
- ✅ Validação de propriedades e métodos
- ✅ Comportamento esperado vs. real
- ✅ Tratamento de erros

## Casos de Teste por Funcionalidade

### DecisorTerminaComB
- Palavras que terminam com 'b': "b", "ab", "aab", "bbb"
- Palavras que não terminam com 'b': "a", "ba", ""

### DecisorMultiplo3B
- 0 b's: "", "aaa" (múltiplo de 3)
- 3 b's: "bbb", "ababab" (múltiplo de 3)
- 1-2 b's: "b", "bb", "abab" (não múltiplo)

### ReconhecedorSemiDecisor
- Válidas: "", "ab", "aabb", "aaabbb"
- Inválidas: "a", "b", "aab", "abb", "ba", "abab"

### SimuladorAFD
- Número par de 'a': "", "aa", "aaaa", "bb", "aabb"
- Número ímpar de 'a': "a", "aaa", "aaaaa", "aba"

## Tecnologias Utilizadas
- **xUnit**: Framework de testes
- **Theory/InlineData**: Testes parametrizados
- **Fact**: Testes unitários simples
- **.NET 9**: Plataforma de execução